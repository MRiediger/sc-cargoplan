using System.Runtime.InteropServices;

namespace CargoPlan.App.Vr;

/// <summary>
/// The few D3D11 calls the WGC feed needs (T14.7a, D131), own COM through vtable slots instead of a package (S14.7 G3).
/// Slots counted from the C vtables in Windows Kits 10.0.26100.0 <c>um\d3d11.h</c> (ID3D11DeviceVtbl,
/// ID3D11DeviceContextVtbl, ID3D11Texture2DVtbl); IIDs from <c>shared\dxgi.h</c>, <c>um\d3d11.h</c>,
/// <c>um\windows.graphics.directx.direct3d11.interop.h</c> and <c>um\Windows.Graphics.Capture.Interop.h</c>. Every
/// returned pointer carries a reference the caller releases (<see cref="Marshal.Release"/>).
/// </summary>
internal static unsafe partial class D3D11
{
    public const uint FormatB8G8R8A8Unorm = 87;
    public const uint UsageDefault = 0;
    public const uint BindShaderResource = 0x8;

    private static readonly Guid IidDxgiDevice = new("54ec77fa-1377-44e6-8c32-88fd5f44c84c");
    private static readonly Guid IidTexture2D = new("6f15aaf2-d208-4e89-9ab4-489535d34f9c");
    private static readonly Guid IidDxgiInterfaceAccess = new("A9B3D012-3DF2-4EE3-B8D1-8695F457D3C1");
    private static readonly Guid IidCaptureItemInterop = new("3628E81B-3CAC-4C60-B7F4-23CE0E0C3356");
    private static readonly Guid IidCaptureItem = new("79C3F95B-31F7-4EC2-A464-632EF5D30760");

    private const int DriverTypeHardware = 1;
    private const uint CreateDeviceBgraSupport = 0x20;
    private const uint SdkVersion = 7;

    // Vtable slots (d3d11.h); 3 is the first method after IUnknown for both interop interfaces.
    private const int DeviceCreateTexture2D = 5;
    private const int ContextCopySubresourceRegion = 46;
    private const int ContextFlush = 111;
    private const int Texture2DGetDesc = 10;
    private const int InteropFirstMethod = 3;

    /// <summary>D3D11_TEXTURE2D_DESC with DXGI_SAMPLE_DESC flattened (Count, Quality).</summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Texture2DDesc
    {
        public uint Width, Height, MipLevels, ArraySize, Format, SampleCount, SampleQuality, Usage, BindFlags, CpuAccessFlags, MiscFlags;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Box
    {
        public uint Left, Top, Front, Right, Bottom, Back;
    }

    // Source: https://learn.microsoft.com/windows/win32/api/d3d11/nf-d3d11-d3d11createdevice
    [LibraryImport("d3d11.dll")]
    private static partial int D3D11CreateDevice(nint adapter, int driverType, nint software, uint flags, nint featureLevels, uint count, uint sdkVersion, out nint device, out int featureLevel, out nint context);

    // Source: https://learn.microsoft.com/windows/win32/api/windows.graphics.directx.direct3d11.interop/nf-windows-graphics-directx-direct3d11-interop-createdirect3d11devicefromdxgidevice
    [LibraryImport("d3d11.dll")]
    private static partial int CreateDirect3D11DeviceFromDXGIDevice(nint dxgiDevice, out nint graphicsDevice);

    /// <summary>The function pointer in <paramref name="slot"/> of a COM object's vtable.</summary>
    public static nint Slot(nint obj, int slot) => (*(nint**)obj)[slot];

    /// <summary>A hardware device with BGRA support (WGC's format) and its immediate context, not thread-safe: one thread.</summary>
    public static (nint Device, nint Context) CreateDevice()
    {
        Marshal.ThrowExceptionForHR(D3D11CreateDevice(0, DriverTypeHardware, 0, CreateDeviceBgraSupport, 0, 0, SdkVersion, out var device, out _, out var context));
        return (device, context);
    }

    /// <summary>The WinRT IDirect3DDevice (an IInspectable*) over our D3D11 device, for the frame pool.</summary>
    public static nint WinRtDevice(nint device)
    {
        Marshal.ThrowExceptionForHR(Marshal.QueryInterface(device, IidDxgiDevice, out var dxgi));
        try
        {
            Marshal.ThrowExceptionForHR(CreateDirect3D11DeviceFromDXGIDevice(dxgi, out var inspectable));
            return inspectable;
        }
        finally
        {
            Marshal.Release(dxgi);
        }
    }

    public static nint CreateTexture(nint device, Texture2DDesc desc)
    {
        nint texture;
        var hr = ((delegate* unmanaged[Stdcall]<nint, Texture2DDesc*, nint, nint*, int>)Slot(device, DeviceCreateTexture2D))(device, &desc, 0, &texture);
        Marshal.ThrowExceptionForHR(hr);
        return texture;
    }

    public static Texture2DDesc Desc(nint texture)
    {
        Texture2DDesc desc;
        ((delegate* unmanaged[Stdcall]<nint, Texture2DDesc*, void>)Slot(texture, Texture2DGetDesc))(texture, &desc);
        return desc;
    }

    /// <summary>The top left <paramref name="width"/> × <paramref name="height"/> of <paramref name="source"/> into the top left of <paramref name="destination"/>.</summary>
    public static void CopyRegion(nint context, nint destination, nint source, uint width, uint height)
    {
        var box = new Box { Right = width, Bottom = height, Back = 1 };
        ((delegate* unmanaged[Stdcall]<nint, nint, uint, uint, uint, uint, nint, uint, Box*, void>)Slot(context, ContextCopySubresourceRegion))(
            context, destination, 0, 0, 0, 0, source, 0, &box);
    }

    public static void Flush(nint context) => ((delegate* unmanaged[Stdcall]<nint, void>)Slot(context, ContextFlush))(context);

    /// <summary>IDirect3DDxgiInterfaceAccess::GetInterface(IID_ID3D11Texture2D) on a WinRT surface (an IInspectable*).</summary>
    public static nint TextureOf(nint surface)
    {
        Marshal.ThrowExceptionForHR(Marshal.QueryInterface(surface, IidDxgiInterfaceAccess, out var access));
        try
        {
            nint texture;
            var iid = IidTexture2D;
            var hr = ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)Slot(access, InteropFirstMethod))(access, &iid, &texture);
            Marshal.ThrowExceptionForHR(hr);
            return texture;
        }
        finally
        {
            Marshal.Release(access);
        }
    }

    /// <summary>IGraphicsCaptureItemInterop::CreateForWindow on the item's activation factory; returns the item's ABI pointer.</summary>
    public static nint CreateItemForWindow(nint factory, nint hwnd)
    {
        Marshal.ThrowExceptionForHR(Marshal.QueryInterface(factory, IidCaptureItemInterop, out var interop));
        try
        {
            nint item;
            var iid = IidCaptureItem;
            var hr = ((delegate* unmanaged[Stdcall]<nint, nint, Guid*, nint*, int>)Slot(interop, InteropFirstMethod))(interop, hwnd, &iid, &item);
            Marshal.ThrowExceptionForHR(hr);
            return item;
        }
        finally
        {
            Marshal.Release(interop);
        }
    }
}
