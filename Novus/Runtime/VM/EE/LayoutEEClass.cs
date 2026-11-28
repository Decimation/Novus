using System.Runtime.InteropServices;
using Novus.Imports;
using Novus.Imports.Attributes;
using Novus.Win32;

// ReSharper disable IdentifierTypo

// ReSharper disable InconsistentNaming

namespace Novus.Runtime.VM.EE;

/// <summary>
/// Substructure of <see cref="EEClass"/>
/// </summary>
[NativeStructure]
[StructLayout(LayoutKind.Explicit)]
public unsafe struct LayoutEEClass
{

	public const int OFFSET_LAYOUTINFO       = 0x58;
	public const int OFFSET_NATIVELAYOUTINFO = 0x60;

	static LayoutEEClass()
	{
		if (ObjectUtility.EEClassSize != OFFSET_LAYOUTINFO) {
			throw new ImportException($"{nameof(ObjectUtility.EEClassSize)} != {nameof(OFFSET_LAYOUTINFO)}");
		}
	}

	/*
 struct __cppobj LayoutEEClass : EEClass // sizeof=0x68
	   00000000 {
	   00000058     EEClassLayoutInfo m_LayoutInfo;
	   0000005C     // padding byte
	   0000005D     // padding byte
	   0000005E     // padding byte
	   0000005F     // padding byte
	   00000060     Volatile<EEClassNativeLayoutInfo *> m_nativeLayoutInfo;
	   00000068 };
 */

	[field: FieldOffset(OFFSET_LAYOUTINFO)]
	internal EEClassLayoutInfo LayoutInfo;

	[field: FieldOffset(OFFSET_NATIVELAYOUTINFO)]
	internal EEClassNativeLayoutInfo* NativeLayoutInfo;

}