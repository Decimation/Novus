using System.Runtime.InteropServices;
using System.Text;
using Novus.Win32.Structures.Other;
using Novus.Win32.Structures.User32;
using InputRecord = Novus.Win32.Structures.User32.InputRecord;

// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo
// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedMember.Local

namespace Novus.Win32;
#pragma warning disable CA1401, CA2101,SYSLIB1054
public static unsafe partial class Native
{

	[DllImport(COMDLG32_DLL)]
	public static extern int CommDlgExtendedError();

	[DllImport(USER32_DLL)]
	public static extern nint CreateWindowEx(int  dwExStyle, string lpClassName, string lpWindowName, uint dwStyle,
	                                         int  x,         int    y,           int    nWidth,       int  nHeight, nint hWndParent, nint hMenu,
	                                         nint hInstance, nint   lpParam);

	[DllImport(USER32_DLL)]
	public static extern bool DestroyWindow(nint hwnd);

	[DllImport(USER32_DLL, CharSet = CharSet.Auto)]
	public static extern int GetDlgItem(nint hDlg, int nIDDlgItem);

	[DllImport(COMDLG32_DLL, CharSet = CharSet.Auto, SetLastError = true)]
	[return: MA(UT.Bool)]
	public static extern bool GetOpenFileName([In] [Out] ref OpenFileName lpofn);

	[DllImport(USER32_DLL)]
	public static extern nint GetParent(nint hWnd);

	[DllImport(USER32_DLL)]
	public static extern bool GetWindowRect(nint hWnd, ref RECT lpRect);

	[DllImport(USER32_DLL)]
	[return: MA(UT.Bool)]
	public static extern bool SetWindowPos(nint hWnd, nint hWndInsertAfter, int X, int Y, int cx, int cy, WindowFlags uFlags);

	[DllImport(USER32_DLL, SetLastError = false)]
	public static extern nint GetDesktopWindow();

	[DllImport(USER32_DLL, SetLastError = true)]
	public static extern nint FindWindowEx(nint   parentHandle, nint childAfter, string className,
	                                       string windowTitle);

	[DllImport(USER32_DLL, SetLastError = true, CharSet = CharSet.Unicode)]
	public static extern nint FindWindow(nint zeroOnly, string lpWindowName);

	[DllImport(USER32_DLL, CharSet = CharSet.Auto, ExactSpelling = true)]
	public static extern nint GetForegroundWindow();

	[DllImport(USER32_DLL, CharSet = CharSet.Auto, SetLastError = true)]
	public static extern int GetWindowThreadProcessId(nint handle, out int processId);

	[DllImport(USER32_DLL)]
	[return: MA(UT.Bool)]
	public static extern bool FlashWindowEx(ref FlashWInfo pwfi);

	[DllImport(USER32_DLL)]
	public static extern MessageBoxResult MessageBox(nint              hWnd, string text, string caption,
	                                                 MessageBoxOptions options);

	[DllImport(USER32_DLL)]
	public static extern uint SendInput(uint nInputs, [MA(UT.LPArray)] [In] InputRecord[] pInputs, int cbSize);

	[DllImport(USER32_DLL)]
	[return: MA(UT.Bool)]
	public static extern bool PostMessage(nint hWnd, uint msg, int wParam, int lParam);

	[DllImport(USER32_DLL)]
	public static extern nint SendMessage(nint                   hWnd, int msg, nint wParam,
	                                      [MA(UT.LPWStr)] string lParam);

	[DllImport(USER32_DLL)]
	public static extern nint SendMessage(nint                   hWnd, int msg, int wParam,
	                                      [MA(UT.LPWStr)] string lParam);

	[DllImport(USER32_DLL)]
	public static extern nint SendMessage(nint hWnd, int msg, nint wParam, nint lParam);

	[DllImport(USER32_DLL, SetLastError = true)]
	[return: MA(UT.Bool)]
	public static extern bool GetMessage(ref   Message lpMsg, [Opt] nint hWnd, [Opt] uint wMsgFilterMin,
	                                     [Opt] uint    wMsgFilterMax);

	[DllImport(USER32_DLL)]
	public static extern nint GetMessageExtraInfo();

	[DllImport(USER32_DLL, SetLastError = true, CharSet = CharSet.Unicode)]
	public static extern uint RegisterWindowMessage(string lpString);

	[DllImport(USER32_DLL)]
	public static extern nint DispatchMessage(ref Message lpMsg);

	[DllImport(USER32_DLL, SetLastError = false)]
	[return: MA(UT.Bool)]
	public static extern bool TranslateMessage(ref Message lpMsg);

	[DllImport(USER32_DLL, SetLastError = false)]
	public static extern void PostQuitMessage([Opt] int nExitCode);

	[DllImport(USER32_DLL, SetLastError = true)]
	[return: MA(UT.Bool)]
	public static extern bool PostThreadMessage(uint       idThread, uint Msg, [Opt] nint wParam,
	                                            [Opt] nint lParam);

#region Key

	[DllImport(USER32_DLL)]
	public static extern short GetKeyState(VirtualKey k);

	[DllImport(USER32_DLL)]
	public static extern short GetAsyncKeyState(VirtualKey k);

	[DllImport(USER32_DLL)]
	[return: MA(UT.Bool)]
	public static extern bool GetKeyboardState([MA(UT.LPArray)] [In] byte[] r);

	[DllImport(USER32_DLL, SetLastError = false, ExactSpelling = true)]
	public static extern void keybd_event(byte bVk, byte bScan, KeyEventFlags dwFlags, nint dwExtraInfo = default);

	[DllImport(USER32_DLL, SetLastError = true, ExactSpelling = true)]
	[return: MA(UT.Bool)]
	public static extern bool RegisterHotKey(nint hWnd, int id, HotKeyModifiers fsModifiers, uint vk);

	[DllImport(USER32_DLL, SetLastError = true, ExactSpelling = true)]
	[return: MA(UT.Bool)]
	public static extern bool UnregisterHotKey(nint hWnd, int id);

#endregion

	[DllImport(USER32_DLL)]
	public static extern nint GetFocus();

	[DllImport(USER32_DLL)]
	[return: MA(UT.Bool)]
	public static extern bool SetForegroundWindow(nint hWnd);

	[DllImport(USER32_DLL, CharSet = CharSet.Auto, SetLastError = true)]
	public static extern int GetWindowText(nint hWnd, StringBuilder lpString, int nMaxCount);

	[DllImport(USER32_DLL, CharSet = CharSet.Auto)]
	public static extern int GetWindowTextLength(nint hWnd);

	public delegate bool EnumWindowsProc(nint hWnd, ref SearchData data);

	[DllImport(USER32_DLL)]
	[return: MA(UT.Bool)]
	public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, ref SearchData data);

	[DllImport(USER32_DLL, SetLastError = true, CharSet = CharSet.Auto)]
	public static extern int GetClassName(nint hWnd, StringBuilder lpClassName, int nMaxCount);

#region Clipboard

	/// <summary>
	/// Retrieves the name of the format from the clipboard.
	/// </summary>
	/// <param name="format">The type of format to be retrieved. This parameter must not specify any of the predefined clipboard formats.</param>
	/// <param name="lpszFormatName">The format name string.</param>
	/// <param name="cchMaxCount">
	/// The length of the <paramref name="lpszFormatName"/> buffer, in characters. The buffer must be large enough to include the
	/// terminating null character; otherwise, the format name string is truncated to <paramref name="cchMaxCount"/>-1 characters.
	/// </param>
	/// <returns>
	/// If the function succeeds, the return value is the number of characters copied to the buffer.
	/// If the function fails, the return value is zero. To get extended error information, call <see cref="Marshal.GetLastWin32Error"/>.
	/// </returns>
	[DllImport(USER32_DLL, SetLastError = true, CharSet = CharSet.Unicode)]
	public static extern int GetClipboardFormatName(uint format, [Out] StringBuilder lpszFormatName, int cchMaxCount);

	[LibraryImport(USER32_DLL, SetLastError = true)]
	public static partial nint GetClipboardData(uint uFormat);

	[LibraryImport(USER32_DLL, SetLastError = true)]
	public static partial nint SetClipboardData(uint uFormat, void* hMem);

	[LibraryImport(USER32_DLL, SetLastError = true)]
	[return: MA(UT.Bool)]
	public static partial bool OpenClipboard(nint hWndNewOwner);

	[LibraryImport(USER32_DLL, SetLastError = true)]
	[return: MA(UT.Bool)]
	public static partial bool CloseClipboard();

	[LibraryImport(USER32_DLL, SetLastError = true)]
	[return: MA(UT.Bool)]
	public static partial bool EmptyClipboard();

	[LibraryImport(USER32_DLL, SetLastError = true)]
	[return: MA(UT.Bool)]
	public static partial bool IsClipboardFormatAvailable(uint uFormat);

	[LibraryImport(USER32_DLL, SetLastError = true)]
	public static partial uint EnumClipboardFormats(uint uFormat);

	[LibraryImport(USER32_DLL, SetLastError = true)]
	public static partial int CountClipboardFormats();

	[LibraryImport(USER32_DLL, SetLastError = true)]
	public static partial int GetClipboardSequenceNumber();

	[LibraryImport(USER32_DLL, SetLastError = true)]
	[return: MA(UT.Bool)]
	public static partial bool AddClipboardFormatListener(nint hwnd);

	[LibraryImport(USER32_DLL, SetLastError = true)]
	[return: MA(UT.Bool)]
	public static partial bool RemoveClipboardFormatListener(nint hwnd);

	[LibraryImport(USER32_DLL, SetLastError = true)]
	public static partial nint SetClipboardViewer(nint hWndNewViewer);

#endregion

	// See http://msdn.microsoft.com/en-us/library/ms633541%28v=vs.85%29.aspx
	// See http://msdn.microsoft.com/en-us/library/ms649033%28VS.85%29.aspx
	[LibraryImport(USER32_DLL)]
	public static partial nint SetParent(nint hWndChild, nint hWndNewParent);

	[DllImport(USER32_DLL, SetLastError = true, ExactSpelling = true)]
	[return: MA(UT.Bool)]
	public static extern bool KillTimer([Opt] nint hWnd, nint uIDEvent);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	public delegate void TimerProc(nint hwnd, uint uMsg, nint idEvent, uint dwTime);

	[DllImport(USER32_DLL, SetLastError = true, ExactSpelling = true)]
	public static extern nint SetTimer([Opt] nint      hWnd, [Opt] nint nIDEvent, [Opt] uint uElapse,
	                                   [Opt] TimerProc lpTimerFunc);

	public const int MF_BYCOMMAND = 0x00000000;


	[DllImport(USER32_DLL)]
	public static extern int DeleteMenu(nint hMenu, int nPosition, int wFlags);

	[DllImport(USER32_DLL)]
	public static extern nint GetSystemMenu(nint hWnd, bool bRevert);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	public delegate nint WndProc(nint hWnd, WindowMessage msg, void* wParam, void* lParam);

	[DllImport(USER32_DLL, SetLastError = true)]
	[return: MA(UT.U2)]
	public static extern short RegisterClassEx(ref WndClassEx lpwcx);

	[LibraryImport(USER32_DLL)]
	[return: MA(UT.Bool)]
	public static partial bool ShowWindow(nint hWnd, int nCmdShow);

	[LibraryImport(USER32_DLL)]
	[return: MA(UT.Bool)]
	public static partial bool IsIconic(nint hWnd);

	[LibraryImport(USER32_DLL)]
	[return: MA(UT.Bool)]
	public static partial bool BringWindowToTop(nint hWnd);

	[LibraryImport(USER32_DLL)]
	[return: MA(UT.Bool)]
	public static partial bool AttachThreadInput(uint idAttach, uint idAttachTo, [MA(UT.Bool)] bool fAttach);

	[LibraryImport(USER32_DLL, SetLastError = true)]
	[return: MA(UT.Bool)]
	public static partial bool AllowSetForegroundWindow(int dwProcessId);

	public static void BringConsoleWindowToFront() => FocusWindow(GetConsoleWindow());

	public static bool FocusWindow(nint hWnd, bool simAltTabKey = false, bool attachThreadInp = false)
	{
		if (IsIconic(hWnd))
			ShowWindow(hWnd, (int) ShowCommands.SW_RESTORE);

		if (GetForegroundWindow() == hWnd || SetForegroundWindow(hWnd))
			return true;

		if (simAltTabKey) {
			// Tap Alt: we become the "last input" process, which lifts the foreground lock
			keybd_event((byte) VirtualKey.MENU, 0, KeyEventFlags.EXTENDEDKEY);
			keybd_event((byte) VirtualKey.MENU, 0, KeyEventFlags.EXTENDEDKEY | KeyEventFlags.KEYUP);
		}

		if (SetForegroundWindow(hWnd))
			return true;

		uint fg  = (uint) GetWindowThreadProcessId(GetForegroundWindow(), out _);
		uint cur = GetCurrentThreadId();

		if (attachThreadInp) {
			// Fallback: share input state with the current foreground thread
			if (fg == 0 || fg == cur)
				return false;

			AttachThreadInput(cur, fg, true);
		}

		try {
			BringWindowToTop(hWnd);
			return SetForegroundWindow(hWnd);
		}
		finally {
			if (attachThreadInp) {
				AttachThreadInput(cur, fg, false);
			}
		}

	}

}