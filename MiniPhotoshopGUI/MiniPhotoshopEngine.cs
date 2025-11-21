using System;
using System.Runtime.InteropServices;

public static class MiniPhotoshopEngine
{
    [DllImport("MiniPhotoshopEngine.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr MP_LoadImage(string filename);

    [DllImport("MiniPhotoshopEngine.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern int MP_GetWidth(IntPtr img);

    [DllImport("MiniPhotoshopEngine.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern int MP_GetHeight(IntPtr img);

    [DllImport("MiniPhotoshopEngine.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr MP_GetBuffer(IntPtr img);

    [DllImport("MiniPhotoshopEngine.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern void MP_FreeImage(IntPtr img);
}
