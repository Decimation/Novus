// Author: Deci | Project: Novus | Name: SearchData.cs
// Date: 2026/12/13 @ 12:12:12

using JetBrains.Annotations;

namespace Novus.Win32.Structures.User32;

[UI(ImplicitUseTargetFlags.WithMembers)]
public class SearchData
{

	public string Wndclass;
	public string Title;
	public nint   hWnd;

}