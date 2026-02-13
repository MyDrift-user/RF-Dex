using System.Runtime.InteropServices;

namespace RF_DEX.Core;

/// <summary>
/// Raw P/Invoke declarations for the Windows Magnification API.
/// </summary>
static class MagnificationApi
{
    [DllImport("magnification.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool MagInitialize();

    [DllImport("magnification.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool MagUninitialize();

    [DllImport("magnification.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool MagSetFullscreenColorEffect(ref ColorEffect pEffect);

    // The colour-effect matrix is a 5×5 float matrix (row-major), same
    // layout as System.Drawing.Imaging.ColorMatrix but P/Invoked directly.
    [StructLayout(LayoutKind.Sequential)]
    internal struct ColorEffect
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 25)]
        public float[] transform;  // 5×5 row-major
    }
}
