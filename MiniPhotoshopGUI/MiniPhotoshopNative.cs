using System;
using System.Runtime.InteropServices;

internal static class MiniPhotoshopNative
{
    private const string DLL = "MiniPhotoshopEngine.dll";

    // Load image → return pointer (IntPtr)
    [DllImport(DLL, CallingConvention = CallingConvention.Cdecl,
        CharSet = CharSet.Ansi)]
    public static extern IntPtr MP_LoadImage(string filename);

    // Save image
    [DllImport(DLL, CallingConvention = CallingConvention.Cdecl,
        CharSet = CharSet.Ansi)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static extern bool MP_SaveImage(string filename, IntPtr image);

    // Info
    [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
    public static extern int MP_GetWidth(IntPtr image);

    [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
    public static extern int MP_GetHeight(IntPtr image);

    [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
    public static extern int MP_GetChannels(IntPtr image);

    // Returns pointer to raw pixel buffer
    [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr MP_GetBuffer(IntPtr image);

    // Free memory
    [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
    public static extern void MP_FreeImage(IntPtr image);

    // Edit operations
    [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static extern bool MP_ApplyGrayscale(IntPtr image);

    [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static extern bool MP_ApplyNegative(IntPtr image);

    [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static extern bool MP_ApplyBrightness(IntPtr image, int delta);
}
