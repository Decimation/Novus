using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Novus.Imports;
using Novus.Imports.Attributes;
using Novus.Memory;
using Novus.Numerics;
using Novus.Runtime.VM.EE.Enums;
using Novus.Runtime.VM.Tokens;
using Novus.Win32;

// ReSharper disable IdentifierTypo
// ReSharper disable CommentTypo
// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable UnassignedGetOnlyAutoProperty

namespace Novus.Runtime.VM.EE;
#pragma warning disable CA1069
#pragma warning disable IDE0251

[NativeStructure]
[StructLayout(LayoutKind.Sequential)]
public unsafe struct EEClass
{

	internal void* GuidInfo { get; set; }

	internal EEClassOptionalFields* OptionalFields { get; set; }

	internal MethodTable* MethodTable { get; set; }

	/// <summary>
	/// Relative <see cref="Pointer{T}"/> to <see cref="FieldDesc"/>
	/// </summary>
	internal FieldDesc* FieldDescList { get; set; }

	internal MethodDescChunk* Chunks { get; set; }

	internal CorInterfaceType InterfaceType { get; set; }

	private fixed byte Padding[4];

	// internal void* ObjectHandleDelegate => Union1;

	/*
	internal CorInterfaceType InterfaceType
	{
		get
		{
			ulong ul = (ulong) Union1;
			return (CorInterfaceType) (uint) ul;
		}
	}
	*/

	internal void* CCWTemplate { get; set; }

	internal TypeAttributes Attributes { get; set; }

	internal VMFlags VMFlags { get; set; }

	internal CorElementType NormType { get; set; }

	// internal bool FieldsArePacked { get; set; }

	// internal byte FixedEEClassFields { get; set; }

	internal byte BaseSizePadding { get; set; }

	internal short NumInstanceFields { get; set; }

	internal short NumMethods { get; set; }

	internal short NumStaticFields { get; set; }

	internal short NumHandleStatics { get; set; }

	internal short NumThreadStaticFields { get; set; }

	internal short NumHandleThreadStatics { get; set; }

	internal short NumNonVirtualSlots { get; set; }

	internal uint NonGCStaticFieldBytes { get; set; }

	internal uint NonGCThreadStaticFieldBytes { get; set; }

	/*internal Pointer<ArrayClass> AsArrayClass
	{
		get
		{
			fixed (EEClass* value = &this) {
				Pointer<byte> p = value;
				p += ObjectUtility.EEClassSize;

				return p.Cast<ArrayClass>();
			}
		}
	}

	internal CorElementType ArrayElementType => AsArrayClass.Reference.ElementType;

	internal byte ArrayRank => AsArrayClass.Reference.Rank;*/

	internal Pointer<EEClassLayoutInfo> LayoutInfo
	{
		get
		{

			/*var p2 = Mem.AddressOf(ref this).AddBytes(LayoutEEClass.OFFSET_LAYOUTINFO).Cast<EEClassLayoutInfo>();

			fixed (EEClass* value = &this) {
				var p  = (LayoutEEClass*) value;
				var p1 = &p->LayoutInfo;

				Debug.Assert(p1==p2);
				return p1;
			}*/
			ref var thisOfs = ref Unsafe.AddByteOffset(ref this, LayoutEEClass.OFFSET_LAYOUTINFO);
			ref var p3a     = ref Unsafe.As<EEClass, EEClassLayoutInfo>(ref thisOfs);
			return new Pointer<EEClassLayoutInfo>(ref p3a);

			// fixed (EEClass* value = &this)
			// {
			// 	var sub= RuntimeInfo.ReadSubStructure<EEClass, LayoutEEClass>(value).ToPointer<LayoutEEClass>();
			//
			// 	return &sub->LayoutInfo;
			// }
		}
	}

	/// <summary>
	///     <see cref="FieldDesc"/> list length
	/// </summary>
	internal int FieldListLength
	{
		get
		{
			var pClass = MethodTable->EEClass;

			Pointer<MethodTable> pParentMT = MethodTable->Parent;

			int fieldCount = pClass.Reference.NumInstanceFields + pClass.Reference.NumStaticFields;

			if (!pParentMT.IsNull)
				fieldCount -= pParentMT.Reference.EEClass.Reference.NumInstanceFields;

			return fieldCount;
		}
	}

}