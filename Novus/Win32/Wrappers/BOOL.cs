// Author: Deci | Project: Novus | Name: BOOL.cs
// Date: 2026/12/13 @ 12:12:53

namespace Novus.Win32.Wrappers;

/// <summary>
///     Blittable version of Windows BOOL type. It is convenient in situations where
///     manual marshalling is required, or to avoid overhead of regular bool marshalling.
/// </summary>
/// <remarks>
///     Some Windows APIs return arbitrary integer values although the return type is defined
///     as BOOL. It is best to never compare BOOL to TRUE. Always use bResult != BOOL.FALSE
///     or bResult == BOOL.FALSE .
/// </remarks>
public enum BOOL : byte
{

	FALSE = 0,
	TRUE  = 1

}