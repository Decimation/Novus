// Author: Deci | Project: Novus | Name: LayoutFlags.cs
// Date: 2026/11/27 @ 23:11:12

namespace Novus.Runtime.VM.EE.Enums;

[Flags]
public enum LayoutFlags : byte
{

// TRUE if the GC layout of the class is bit-for-bit identical
// to its unmanaged counterpart with the runtime marshalling system
// (i.e. no internal reference fields, no ansi-unicode char conversions required, etc.)
// Used to optimize marshaling.
	Blittable = 0x01,

// unused                         = 0x02,

// When a sequential/explicit type has no fields, it is conceptually
// zero-sized, but actually is 1 byte in length. This holds onto this
// fact and allows us to revert the 1 byte of padding when another
// explicit type inherits from this type.
	ZeroSized = 0x04,

// The size of the struct is explicitly specified in the meta-data.
	HasExplicitSize = 0x08,

// The type recursively has a field that is LayoutKind.Auto and not an enum.
	HasAutoLayoutFieldInLayout = 0x10,

// Type type recursively has a field which is an Int128
	IsOrHasInt128Field = 0x20,

// The type recursively has a field which is a decimal floating-point type
// (Decimal32/Decimal64/Decimal128).
	IsOrHasDecimalField = 0x40,

}