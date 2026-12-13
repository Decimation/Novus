// Author: Deci | Project: Novus | Name: ShFileOpStruct.cs
// Date: 2025/01/23 @ 12:01:18

using System.Runtime.InteropServices;

namespace Novus.Win32.Structures.User32;

/// <remarks>Name: <c>ShFileOpStruct</c></remarks>
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct ShFileOpStruct
{

	public nint hwnd;
	public uint wFunc;
	public string pFrom;
	public string pTo;
	public ushort fFlags;
	public bool fAnyOperationsAborted;
	public nint hNameMappings;
	public string lpszProgressTitle;

}