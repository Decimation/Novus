// Author: Deci | Project: Novus | Name: WndClassEx.cs
// Date: 2026/12/13 @ 12:12:58

using System.Runtime.InteropServices;

namespace Novus.Win32.Structures.User32;

public unsafe struct WndClassEx
{

	public int cbSize;

	public ClassStyles style;

	[MA(UT.FunctionPtr)]
	public Native.WndProc lpfnWndProc;

	public int cbClsExtra;

	public int cbWndExtra;

	public nint hInstance;

	public nint hIcon;

	public nint hCursor;

	public nint hbrBackground;

	public char* lpszMenuName;

	public char* lpszClassName;

	public nint hIconSm;

	public static WndClassEx Create()
	{
		var nw = default(WndClassEx);
		nw.cbSize = Marshal.SizeOf(typeof(WndClassEx));
		return nw;
	}

}