using Novus.Imports;
using Novus.Memory;
using Novus.Runtime.VM.EE;
using System;
using System.Runtime.InteropServices;
using Novus.Imports.Attributes;
using Novus.Numerics;
using Novus.Runtime.VM.Tokens;
using Novus.Utilities;
using Novus.Win32;
using Novus.Runtime.VM.EE.Enums;

// ReSharper disable StructCanBeMadeReadOnly
// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable UnassignedGetOnlyAutoProperty
// ReSharper disable FieldCanBeMadeReadOnly.Local
#pragma warning disable CA1069
#pragma warning disable IDE1006
#pragma warning disable CA1416, IDE0251

namespace Novus.Runtime.VM;

/// <summary>
/// Represents a <see cref="Type"/>> as defined in the CLR
/// </summary>
[NativeStructure]
[StructLayout(LayoutKind.Sequential)]
public unsafe struct MethodTable
{

	static MethodTable()
	{
		Global.Clr.LoadImports(typeof(MethodTable));
	}

	internal short ComponentSize { get; set; }

	internal GenericsFlags GenericsFlags { get; set; }

	internal int BaseSize { get; set; }

	/*internal OptionalSlotsFlags SlotsFlags { get; set; }

	internal short RawToken { get; set; }*/

	internal MethodTableFlags2 Flags2 { get; set; }

	internal ushort RawToken => (ushort) ((uint) Flags2 >> BitCalculator.BITS_PER_BYTE);

	internal short NumVirtuals { get; set; }

	internal short NumInterfaces { get; set; }

	internal MethodTable* Parent { get; set; }

	internal void* Module { get; set; }

	internal MethodTableAuxiliaryData* AuxiliaryData { get; set; }

	internal TypeFlags TypeFlags
	{
		get
		{
			fixed (MethodTable* ptr = &this) {
				return (TypeFlags) (*(int*) ptr);
			}
		}
	}

	/// <summary>
	///     Describes what the union at offset of <see cref="m_union1" />
	///     contains.
	/// </summary>
	internal LowBits LowBits
	{
		get
		{

			long l = m_union1;
			return (LowBits) (l & UNION_MASK);

		}
	}

	internal Pointer<EEClass> EEClass
	{
		get
		{
			fixed (MethodTable* p = &this) {
				var addr    = m_union1;
				var lowBits = union_getLowBits(addr);

				if (lowBits == LowBits.EEClass) {
					return addr;
				}

				var canon = (MethodTable*) union_getPointer(addr);
				return ((Pointer<MethodTable>) canon).Reference.m_union1;

				// return canon->EEClass;
			}

		}
	}

	private const nint UNION_MASK = 1;

	internal static LowBits union_getLowBits(nint pCanonMT)
	{
		return (LowBits) (pCanonMT & (UNION_MASK));
	}

	internal static nint union_getPointer(nint pCanonMT)
	{
		return (pCanonMT & ~UNION_MASK);
	}

	/// <summary>
	///     <para>Union 1</para>
	///     <para><see cref="EEClass" /></para>
	///     <para>Canonical <see cref="MethodTable"/></para>
	/// </summary>
	private nint m_union1;

	// internal Pointer<MethodTable> CanonMethodTable => m_union1;

	internal Pointer<EEClassNativeLayoutInfo> NativeLayoutInfo
	{
		get
		{
			fixed (MethodTable* p = &this) {
				return Func_GetNativeLayoutInfo(p);
			}
		}
	}

	/// <summary>
	///     <para>Union 2</para>
	///     <para>PerInstInfo</para>
	///     <para><see cref="ElementTypeHandle" /></para>
	/// </summary>
	private nint m_union2;

	internal TypeHandle ElementTypeHandle
	{
		get
		{
			fixed (MethodTable* pThis = &this) {
				return *(TypeHandle*) &pThis->m_union2;
			}

		}
	}

	/// <summary>
	///     <para>Union 3</para>
	///     <para><see cref="InterfaceMap" /></para>
	///     <para>MultipurposeSlot2</para>
	/// </summary>
	private nint m_union3;

	internal Pointer<Pointer<byte>> InterfaceMap => (void**) m_union3;

	internal uint Rank
	{
		get
		{
			fixed (MethodTable* pThis = &this) {
				return Func_GetRank(pThis);
			}
		}
	}

	internal int HasLayout
	{
		get
		{
			fixed (MethodTable* pThis = &this) {
				return Func_HasLayout(pThis);
			}
		}

	}

	internal int NumInstanceFieldBytes
	{
		get
		{
			//https://github.com/dotnet/runtime/blob/ae989d4dc9599943d80ff5ba833ec07eead71a11/src/coreclr/vm/methodtable.inl#L125
			// GetBaseSize() - GetClass()->GetBaseSizePadding();
			return BaseSize - EEClass.Reference.BaseSizePadding;
		}
	}

	#region 

	/// <summary>
	/// <see cref="NativeLayoutInfo"/>
	/// </summary>
	[field: ImportClr("Sig_GetNativeLayoutInfo")]
	private static delegate* unmanaged[Thiscall]<MethodTable*, EEClassNativeLayoutInfo*> Func_GetNativeLayoutInfo { get; }

	/// <summary>
	/// <see cref="Rank"/>
	/// </summary>
	[field: ImportClr("Sym_GetRank", ImportType.Symbol)]
	private static delegate* unmanaged[Thiscall]<MethodTable*, uint> Func_GetRank { get; }

	[field: ImportClr("Sym_HasLayout", ImportType.Symbol)]
	private static delegate* unmanaged[Thiscall]<MethodTable*, int> Func_HasLayout { get; }

	#endregion

}

#region Enums

/// <summary>
///     The value of lowest two bits describe what the union contains
///     <remarks>
///         Use with <see cref="MethodTable.LowBits" />
///     </remarks>
/// </summary>
public enum LowBits
{

	/// <summary>
	///     0 - pointer to <see cref="EEClass" />
	///     This <see cref="MethodTable" /> is the canonical method table.
	/// </summary>
	EEClass = 0,

	/// <summary>
	///     2 - pointer to canonical <see cref="MethodTable" />.
	/// </summary>
	MethodTable = 1,

}

#endregion