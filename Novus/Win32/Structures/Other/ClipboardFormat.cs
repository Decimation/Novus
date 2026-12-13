// Author: Deci | Project: Novus | Name: ClipboardFormat.cs
// Date: 2026/12/13 @ 12:12:11

namespace Novus.Win32.Structures.Other;

public enum ClipboardFormat : uint
{

	CF_TEXT        = 1,
	CF_UNICODETEXT = 13,
	CF_OEMTEXT     = 7,
	CF_HDROP       = 15,
	CF_DIB         = 8,
	CF_DIBV5       = 17,
	CF_BITMAP      = 2,

	FileName  = 49158,
	FileNameW = 49159,

	// PNG=49273,

	PNG  = 49299,
	PNG2 = 49496,
	PNG3 = 49343,

	BMP2 = 49443,

	/// <summary>
	/// <see cref="System.Drawing.Bitmap"/>
	/// </summary>
	SystemDrawingBitmap = 50404,

	Text = CF_TEXT | CF_UNICODETEXT | CF_OEMTEXT,

	Image = PNG | PNG2 | PNG3 | BMP2 | CF_BITMAP
}