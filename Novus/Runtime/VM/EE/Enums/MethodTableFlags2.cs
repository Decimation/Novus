// Author: Deci | Project: Novus | Name: MethodTableFlags2.cs
// Date: 2026/11/27 @ 23:11:40

namespace Novus.Runtime.VM.EE.Enums;

/// <summary>
///     <remarks>
///         <para>Alias: flags 2</para>
///         <para>Use with <see cref="MethodTable.Flags2" /></para>
///     </remarks>
/// </summary>
[Flags]
public enum MethodTableFlags2 : uint
{

// enum WFLAGS2_ENUM

	// AS YOU ADD NEW FLAGS PLEASE CONSIDER WHETHER Generics::NewInstantiation NEEDS
	// TO BE UPDATED IN ORDER TO ENSURE THAT METHODTABLES DUPLICATED FOR GENERIC INSTANTIATIONS
	// CARRY THE CORECT FLAGS.

	HasPerInstInfo     = 0x0001,
	DynamicStatics     = 0x0002,
	HasDispatchMapSlot = 0x0004,

	wflags2_unused_2 = 0x0008,

	//unused                            = 0x0010,
	IsIntrinsicType         = 0x0020,
	HasCctor                = 0x0040,
	HasVirtualStaticMethods = 0x0080,

	TokenMask = 0xFFFFFF00,

};