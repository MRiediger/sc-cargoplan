using System.Runtime.InteropServices;

namespace CargoPlan.App.Vr.Spike;

/// <summary>
/// S14.7 spike: the few D3D11 calls WGC needs, own COM through vtable slots (no package). Slots counted from the C vtables in
/// Windows Kits 10.0.26100.0 um/d3d11.h (ID3D11DeviceVtbl, ID3D11DeviceContextVtbl, ID3D11Texture2DVtbl); IIDs from
/// shared/dxgi.h, um/d3d11.h, um/windows.graphics.directx.direct3d11.interop.h, um/Windows.Graphics.Capture.Interop.h.
/// </summary>
internal static unsafe partial class D3D
{
    public static readonly Guid IID_IDXGIDevice = new("54ec77fa-1377-44e6-8c32-88fd5f44c84c");
    public static readonly Guid IID_ID3D11Texture2D = new("6f15aaf2-d208-4e89-9ab4-489535d34f9c");
    public static readonly Guid IID_IDirect3DDxgiInterfaceAccess = new("A9B3D012-3DF2-4EE3-B8D1-8695F457D3C1");
    public static readonly Guid IID_IGraphicsCaptureItemInterop = new("3628E81B-3CAC-4C60-B7F4-23CE0E0C3356");
    public static readonly Guid IID_IGraphicsCaptureItem = new("79C3F95B-31F7-4EC2-A464-632EF5D30760");

    private const int D3D_DRIVER_TYPE_HARDWARE = 1;
    private const uint D3D11_CREATE_DEVICE_BGRA_SUPPORT = 0x20;
    private const uint D3D11_SDK_VERSION = 7;

    public const uint DXGI_FORMAT_B8G8R8A8_UNORM = 87;
    public const uint D3D11_USAGE_DEFAULT = 0;
    public const uint D3D11_USAGE_STAGING = 3;
    public const uint D3D11_BIND_SHADER_RESOURCE = 0x8;
    public const uint D3D11_BIND_RENDER_TARGET = 0x20;
    public const uint D3D11_CPU_ACCESS_READ = 0x20000;
    public const uint D3D11_RESOURCE_MISC_SHARED = 0x2;
    private const uint D3D11_MAP_READ = 1;

    // Vtable slots (d3d11.h).
    private const int DeviceCreateTexture2D = 5;
    private const int DeviceGetImmediateContext = 40;
    private const int ContextMap = 14;
    private const int ContextUnmap = 15;
    private const int ContextCopyResource = 47;
    private const int ContextFlush = 111;
    private const int Texture2DGetDesc = 10;

    [StructLayout(LayoutKind.Sequential)]
    public struct Texture2DDesc
    {
        public uint Width, Height, MipLevels, ArraySize, Format, SampleCount, SampleQuality, Usage, BindFlags, CpuAccessFlags, MiscFlags;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MappedSubresource
    {
        public nint Data;
        public uint RowPitch;
        public uint DepthPitch;
    }

    // Source: https://learn.microsoft.com/windows/win32/api/d3d11/nf-d3d11-d3d11createdevice
    [LibraryImport("d3d11.dll")]
    private static partial int D3D11CreateDevice(nint adapter, int driverType, nint software, uint flags, nint featureLevels, uint count, uint sdkVersion, out nint device, out int featureLevel, out nint context);

    // Source: https://learn.microsoft.com/windows/win32/api/windows.graphics.directx.direct3d11.interop/nf-windows-graphics-directx-direct3d11-interop-createdirect3d11devicefromdxgidevice
    [LibraryImport("d3d11.dll")]
    private static partial int CreateDirect3D11DeviceFromDXGIDevice(nint dxgiDevice, out nint graphicsDevice);

    private static nint Slot(nint obj, int slot) => (*(nint**)obj)[slot];

    public static (nint Device, nint Context) CreateDevice()
    {
        Marshal.ThrowExceptionForHR(D3D11CreateDevice(0, D3D_DRIVER_TYPE_HARDWARE, 0, D3D11_CREATE_DEVICE_BGRA_SUPPORT, 0, 0, D3D11_SDK_VERSION, out var device, out _, out var context));
        return (device, context);
    }

    /// <summary>The WinRT IDirect3DDevice (IInspectable*) over our D3D11 device.</summary>
    public static nint WinRtDevice(nint device)
    {
        Marshal.ThrowExceptionForHR(Marshal.QueryInterface(device, IID_IDXGIDevice, out var dxgi));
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

    public static void CopyResource(nint context, nint destination, nint source) =>
        ((delegate* unmanaged[Stdcall]<nint, nint, nint, void>)Slot(context, ContextCopyResource))(context, destination, source);

    public static void Flush(nint context) => ((delegate* unmanaged[Stdcall]<nint, void>)Slot(context, ContextFlush))(context);

    /// <summary>A staging texture's bytes, top-down BGRA, tightly packed.</summary>
    public static byte[] Read(nint context, nint staging, int width, int height)
    {
        MappedSubresource mapped;
        var hr = ((delegate* unmanaged[Stdcall]<nint, nint, uint, uint, uint, MappedSubresource*, int>)Slot(context, ContextMap))(context, staging, 0, D3D11_MAP_READ, 0, &mapped);
        Marshal.ThrowExceptionForHR(hr);
        try
        {
            var bytes = new byte[width * height * 4];
            for (var row = 0; row < height; row++)
            {
                new ReadOnlySpan<byte>((byte*)mapped.Data + (row * mapped.RowPitch), width * 4).CopyTo(bytes.AsSpan(row * width * 4));
            }

            return bytes;
        }
        finally
        {
            ((delegate* unmanaged[Stdcall]<nint, nint, uint, void>)Slot(context, ContextUnmap))(context, staging, 0);
        }
    }

    /// <summary>IDirect3DDxgiInterfaceAccess::GetInterface(IID_ID3D11Texture2D) on a WinRT surface (IInspectable*).</summary>
    public static nint TextureOf(nint surface)
    {
        Marshal.ThrowExceptionForHR(Marshal.QueryInterface(surface, IID_IDirect3DDxgiInterfaceAccess, out var access));
        try
        {
            nint texture;
            var iid = IID_ID3D11Texture2D;
            // Slot 3: the first method after IUnknown.
            var hr = ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)Slot(access, 3))(access, &iid, &texture);
            Marshal.ThrowExceptionForHR(hr);
            return texture;
        }
        finally
        {
            Marshal.Release(access);
        }
    }

    /// <summary>IGraphicsCaptureItemInterop::CreateForWindow (slot 3) on the item's activation factory.</summary>
    public static nint CreateItemForWindow(nint factory, nint hwnd)
    {
        Marshal.ThrowExceptionForHR(Marshal.QueryInterface(factory, IID_IGraphicsCaptureItemInterop, out var interop));
        try
        {
            nint item;
            var iid = IID_IGraphicsCaptureItem;
            var hr = ((delegate* unmanaged[Stdcall]<nint, nint, Guid*, nint*, int>)Slot(interop, 3))(interop, hwnd, &iid, &item);
            Marshal.ThrowExceptionForHR(hr);
            return item;
        }
        finally
        {
            Marshal.Release(interop);
        }
    }
}
