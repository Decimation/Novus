using System.Runtime.InteropServices;

namespace Novus.Win32.Structures.Other;

[StructLayout(LayoutKind.Sequential)]
public struct RECT
{
	public int Left;
	public int Top;
	public int Right;
	public int Bottom;
}