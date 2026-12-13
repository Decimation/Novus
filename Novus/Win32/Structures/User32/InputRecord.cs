using System.Runtime.InteropServices;

// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo
// ReSharper disable UnusedMember.Global

namespace Novus.Win32.Structures.User32;

[StructLayout(LayoutKind.Sequential)]
public struct InputRecord
{
	public InputType  type;
	public InputUnion Unsafe;
}

/// <summary>
/// Specifies the type of the input event. This member can be one of the following values. 
/// </summary>
public enum InputType : uint
{
	/// <summary>
	/// INPUT_MOUSE = 0x00 (The event is a mouse event. Use the mi structure of the union.)
	/// </summary>
	Mouse = 0,

	/// <summary>
	/// INPUT_KEYBOARD = 0x01 (The event is a keyboard event. Use the ki structure of the union.)
	/// </summary>
	Keyboard = 1,

	/// <summary>
	/// INPUT_HARDWARE = 0x02 (Windows 95/98/Me: The event is from input hardware other than a keyboard or mouse. Use the hi structure of the union.)
	/// </summary>
	Hardware = 2,
}

[StructLayout(LayoutKind.Sequential)]
public struct MouseInput
{
	public int             dx;
	public int             dy;
	public int             mouseData;
	public MouseEventFlags dwFlags;
	public uint            time;
	public nuint         dwExtraInfo;
}

[StructLayout(LayoutKind.Sequential)]
public struct KeyboardInput
{
	public VirtualKey    wVk;
	public ScanCodeShort wScan;
	public KeyEventFlags dwFlags;
	public int           time;
	public nuint       dwExtraInfo;
}


[StructLayout(LayoutKind.Sequential)]
public struct HardwareInput
{
	public int   uMsg;
	public short wParamL;
	public short wParamH;
}

[StructLayout(LayoutKind.Explicit)]
public struct InputUnion
{
	[FieldOffset(0)]
	public MouseInput mi;

	[FieldOffset(0)]
	public KeyboardInput ki;

	[FieldOffset(0)]
	public HardwareInput hi;
}