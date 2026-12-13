// Author: Deci | Project: Novus | Name: SysCommand.cs
// Date: 2026/12/13 @ 12:12:00

namespace Novus.Win32.Structures.Other;

public enum SysCommand : uint
{

	SC_CLOSE    = 0xF060,
	SC_MINIMIZE = 0xF020,
	SC_MAXIMIZE = 0xF030,
	SC_SIZE     = 0xF000,

}