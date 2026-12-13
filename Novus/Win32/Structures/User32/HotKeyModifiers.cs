// Author: Deci | Project: Novus | Name: HotKeyModifiers.cs
// Date: 2026/12/13 @ 12:12:07

namespace Novus.Win32.Structures.User32;

[Flags]
public enum HotKeyModifiers
{

	/// <summary>Nothing held down.</summary>
	MOD_NONE = 0,

	/// <summary>Either ALT key must be held down.</summary>
	MOD_ALT = 0x0001,

	/// <summary>Either CTRL key must be held down.</summary>
	MOD_CONTROL = 0x0002,

	/// <summary>Either SHIFT key must be held down.</summary>
	MOD_SHIFT = 0x0004,

	/// <summary>
	/// Either WINDOWS key was held down. These keys are labeled with the Windows logo. Keyboard shortcuts that involve the WINDOWS
	/// key are reserved for use by the operating system.
	/// </summary>
	MOD_WIN = 0x0008,

	/// <summary>
	/// Changes the hotkey behavior so that the keyboard auto-repeat does not yield multiple hotkey notifications.
	/// <para>Windows Vista: This flag is not supported.</para>
	/// </summary>
	MOD_NOREPEAT = 0x4000,

}