using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using Novus.Imports;
using Novus.Imports.Attributes;
using Novus.Memory;
using Novus.Numerics;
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

	/// <summary>
	///     <para>Union 1</para>
	///     <para><see cref="ObjectHandleDelegate" /></para>
	///     <para><see cref="InterfaceType" /></para>
	/// </summary>
	private void* Union1 { get; set; }

	internal void* ObjectHandleDelegate => Union1;

	internal CorInterfaceType InterfaceType
	{
		get
		{
			ulong ul = (ulong) Union1;
			return (CorInterfaceType) (uint) ul;
		}
	}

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

	// internal Pointer<FieldDesc> FieldList
	// {
	// 	get
	// 	{
	// 		const int FD_LIST_FIELD_OFFSET = 24;
	//
	// 		return (FieldDesc*) RuntimeInfo.FieldOffset(ref this, FD_LIST_FIELD_OFFSET, FieldDescList);
	// 	}
	// }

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

			var p2 = Mem.AddressOf(ref this).AddBytes(LayoutEEClass.OFFSET_LAYOUTINFO).Cast<EEClassLayoutInfo>();

			fixed (EEClass* value = &this) {
				var p  = (LayoutEEClass*) value;
				var p1 = &p->LayoutInfo;

				Debug.Assert(p1==p2);
				return p1;
			}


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

	/*internal int NumInstanceFields => GetPackableField(EEClassFieldId.NumInstanceFields);

	internal int NumStaticFields => GetPackableField(EEClassFieldId.NumStaticFields);

	internal int NumMethods => GetPackableField(EEClassFieldId.NumMethods);

	internal int NumNonVirtualSlots => GetPackableField(EEClassFieldId.NumNonVirtualSlots);

	private int GetPackableField(EEClassFieldId eField)
	{
		uint u  = (uint) eField;
		var  pf = new PackedFieldsReader(PackedFields.Cast<uint>(), (int) EEClassFieldId.COUNT);
		return (int) (FieldsArePacked ? pf.GetPackedField(u) : pf.GetUnpackedField(u));
	}

	private Pointer<byte> PackedFields
	{
		get
		{
			fixed (EEClass* value = &this) {
				var thisptr = (Pointer<byte>) value;
				return thisptr.AddBytes(FixedEEClassFields);
			}
		}
	}*/

	/*00000000 struct __cppobj EEClass // sizeof=0x58
	00000000 {                       // XREF: DelegateEEClass/r
	00000000                     // ArrayClass/r ...
	00000000     GuidInfo *                        m_pGuidInfo;
	00000008     EEClassOptionalFields *           m_rpOptionalFields;
	00000010     MethodTable *                     m_pMethodTable;
	00000018     FieldDesc *                       m_pFieldDescList;
	00000020     MethodDescChunk *                 m_pChunks;
	00000028     $F619AB4F24B57B7A755B141AF9575F12 ___u5;
	00000030     ComCallWrapperTemplate *          m_pccwTemplate;
	00000038     unsigned int                      m_dwAttrClass;
	0000003C                                       unsigned int m_VMFlags;
	00000040     unsigned __int8                   m_NormType;
	00000041     unsigned __int8                   m_cbBaseSizePadding;
	00000042     unsigned __int16                  m_NumInstanceFields;
	00000044     unsigned __int16                  m_NumMethods;
	00000046     unsigned __int16                  m_NumStaticFields;
	00000048     unsigned __int16                  m_NumHandleStatics;
	0000004A                                       unsigned __int16 m_NumThreadStaticFields;
	0000004C                                       unsigned __int16 m_NumHandleThreadStatics;
	0000004E     unsigned __int16                  m_NumNonVirtualSlots;
	00000050     unsigned int                      m_NonGCStaticFieldBytes;
	00000054     unsigned int                      m_NonGCThreadStaticFieldBytes;
	00000058 };*/
}

[Flags]
public enum LayoutFlags : byte
{

	/// <summary>
	///     TRUE if the GC layout of the class is bit-for-bit identical
	///     to its unmanaged counterpart (i.e. no internal reference fields,
	///     no ansi-unicode char conversions required, etc.) Used to
	///     optimize marshaling.
	/// </summary>
	Blittable = 0x01,

	/// <summary>
	///     Is this type also sequential in managed memory?
	/// </summary>
	ManagedSequential = 0x02,

	/// <summary>
	///     When a sequential/explicit type has no fields, it is conceptually
	///     zero-sized, but actually is 1 byte in length. This holds onto this
	///     fact and allows us to revert the 1 byte of padding when another
	///     explicit type inherits from this type.
	/// </summary>
	ZeroSized = 0x04,

	/// <summary>
	///     The size of the struct is explicitly specified in the meta-data.
	/// </summary>
	HasExplicitSize = 0x08,

	/// <summary>
	///     Whether a native struct is passed in registers.
	/// </summary>
	NativePassInRegisters = 0x10,

	R4HFA = 0x10,

	R8HFA = 0x20

}

public enum EEClassFieldId : uint
{

	NumInstanceFields = 0,
	NumMethods,
	NumStaticFields,
	NumHandleStatics,
	NumBoxedStatics,
	NonGCStaticFieldBytes,
	NumThreadStaticFields,
	NumHandleThreadStatics,
	NumBoxedThreadStatics,
	NonGCThreadStaticFieldBytes,
	NumNonVirtualSlots,
	COUNT

}

[Flags]
public enum VMFlags : uint
{

	LayoutDependsOnOtherModules = 0x00000001,
	Delegate                    = 0x00000002,

	/// <summary>
	///     Value type Statics in this class will be pinned
	/// </summary>
	FixedAddressVtStatics = 0x00000020,
	HasLayout        = 0x00000040,
	IsNested         = 0x00000080,
	IsEquivalentType = 0x00000200,

	//   OVERLAYED is used to detect whether Equals can safely optimize to a bit-compare across the structure.
	HasOverlayedFields = 0x00000400,

	// Set this if this class or its parent have instance fields which
	// must be explicitly inited in a constructor (e.g. pointers of any
	// kind, gc or native).
	//
	// Currently this is used by the verifier when verifying value classes
	// - it's ok to use uninitialized value classes if there are no
	// pointer fields in them.
	HasFieldsWhichMustBeInited = 0x00000800,

	UnsafeValueType = 0x00001000,

	/// <summary>
	///     <see cref="BestFitMapping" /> and <see cref="ThrowOnUnmappableChar" /> are valid only if this is set
	/// </summary>
	BestFitMappingInited = 0x00002000,
	BestFitMapping        = 0x00004000, // BestFitMappingAttribute.Value
	ThrowOnUnmappableChar = 0x00008000, // BestFitMappingAttribute.ThrowOnUnmappableChar

	// unused                              = 0x00010000,
	NoGuid             = 0x00020000,
	HasNonPublicFields = 0x00040000,

	// unused                              = 0x00080000,
	ContainsStackPtr = 0x00100000,

	/// <summary>
	///     Would like to have 8-byte alignment
	/// </summary>
	PreferAlign8 = 0x00200000,

	// unused                              = 0x00400000,

	SparseForCominterop = 0x00800000,

	// interfaces may have a coclass attribute
	HasCoClassAttrib   = 0x01000000,
	ComEventItfMask    = 0x02000000, // class is a special COM event interface
	ProjectedFromWinRT = 0x04000000,
	ExportedToWinRT    = 0x08000000,

	// This one indicates that the fields of the valuetype are
	// not tightly packed and is used to check whether we can
	// do bit-equality on value types to implement ValueType::Equals.
	// It is not valid for classes, and only matters if ContainsPointer
	// is false.
	NotTightlyPacked = 0x10000000,

	// True if methoddesc on this class have any real (non-interface) methodimpls
	ContainsMethodImpls        = 0x20000000,
	MarshalingTypeMask         = 0xc0000000,
	MarshalingTypeInhibit      = 0x40000000,
	MarshalingTypeFreeThreaded = 0x80000000,
	MarshalingTypeStandard     = 0xc0000000

}