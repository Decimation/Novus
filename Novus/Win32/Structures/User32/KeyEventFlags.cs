// Author: Deci | Project: Novus | Name: KeyEventFlags.cs
// Date: 2026/12/13 @ 12:12:04

// ReSharper disable IdentifierTypo

namespace Novus.Win32.Structures.User32;

[Flags]
public enum KeyEventFlags
{

	KEYDOWN = 0x0000,

	/// <summary>If specified, the scan code was preceded by a prefix byte having the value 0xE0 (224).</summary>
	EXTENDEDKEY = 0x0001,

	/// <summary>If specified, the key is being released. If not specified, the key is being depressed.</summary>
	KEYUP = 0x0002,

	/// <summary>
	/// If specified, the system synthesizes a VK_PACKET keystroke. The wVk parameter must be zero. This flag can only be combined
	/// with the KEYUP flag. For more information, see the Remarks section.
	/// </summary>
	UNICODE = 0x0004,

	/// <summary>If specified, wScan identifies the key and wVk is ignored.</summary>
	SCANCODE = 0x0008,

}