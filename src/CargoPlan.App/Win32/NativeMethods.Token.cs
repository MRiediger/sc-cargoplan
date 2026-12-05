using System.Runtime.InteropServices;

namespace CargoPlan.App.Win32;

/// <summary>
/// Whether a process runs as administrator (K18, D134): a read-only look at its token, with the rights Windows has for
/// exactly that (PROCESS_QUERY_LIMITED_INFORMATION, TOKEN_QUERY). Nothing is written, nothing goes into the game (EAC).
/// </summary>
internal static partial class NativeMethods
{
    // Source: https://learn.microsoft.com/en-us/windows/win32/procthread/process-security-and-access-rights
    private const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;

    // Source: https://learn.microsoft.com/en-us/windows/win32/secauthz/access-rights-for-access-token-objects
    private const uint TOKEN_QUERY = 0x0008;

    // TOKEN_INFORMATION_CLASS.TokenElevation; its buffer is a TOKEN_ELEVATION, one DWORD, non-zero = elevated.
    // Sources: https://learn.microsoft.com/en-us/windows/win32/api/winnt/ne-winnt-token_information_class
    //          https://learn.microsoft.com/en-us/windows/win32/api/winnt/ns-winnt-token_elevation
    private const int TokenElevation = 20;

    /// <summary>
    /// True if the process runs as administrator, false if not; null if it can't be opened or is gone (a denied process
    /// is unknown, not elevated: a launcher subprocess denies it, measured 04.12.2026). Never throws.
    /// </summary>
    public static bool? IsProcessElevated(int processId)
    {
        var process = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, (uint)processId);
        if (process == 0)
        {
            return null;
        }

        try
        {
            if (!OpenProcessToken(process, TOKEN_QUERY, out var token))
            {
                return null;
            }

            try
            {
                return GetTokenInformation(token, TokenElevation, out var elevated, sizeof(uint), out _) ? elevated != 0 : null;
            }
            finally
            {
                CloseHandle(token);
            }
        }
        finally
        {
            CloseHandle(process);
        }
    }

    // Source: https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-openprocess
    [LibraryImport("kernel32.dll", SetLastError = true)]
    private static partial nint OpenProcess(uint dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, uint dwProcessId);

    // Source: https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-openprocesstoken
    [LibraryImport("advapi32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool OpenProcessToken(nint processHandle, uint desiredAccess, out nint tokenHandle);

    // Source: https://learn.microsoft.com/en-us/windows/win32/api/securitybaseapi/nf-securitybaseapi-gettokeninformation
    [LibraryImport("advapi32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetTokenInformation(
        nint tokenHandle, int tokenInformationClass, out uint tokenInformation, uint tokenInformationLength, out uint returnLength);

    // Source: https://learn.microsoft.com/en-us/windows/win32/api/handleapi/nf-handleapi-closehandle
    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool CloseHandle(nint handle);
}
