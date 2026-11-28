// Author: Deci | Project: Novus | Name: EETypeElementType.cs
// Date: 2026/11/27 @ 23:11:18

// ReSharper disable InconsistentNaming
namespace Novus.Runtime.VM.EE.Enums;

// This should match the TypeFlags enum in the managed type system.
public enum EETypeElementType : byte
{

	// Primitive
	ElementType_Unknown = 0x00,
	ElementType_Void    = 0x01,
	ElementType_Boolean = 0x02,
	ElementType_Char    = 0x03,
	ElementType_SByte   = 0x04,
	ElementType_Byte    = 0x05,
	ElementType_Int16   = 0x06,
	ElementType_UInt16  = 0x07,
	ElementType_Int32   = 0x08,
	ElementType_UInt32  = 0x09,
	ElementType_Int64   = 0x0A,
	ElementType_UInt64  = 0x0B,
	ElementType_IntPtr  = 0x0C,
	ElementType_UIntPtr = 0x0D,
	ElementType_Single  = 0x0E,
	ElementType_Double  = 0x0F,

	ElementType_ValueType = 0x10,

	// Enum = 0x11, // EETypes store enums as their underlying type
	ElementType_Nullable = 0x12,

	// Unused 0x13,

	ElementType_Class     = 0x14,
	ElementType_Interface = 0x15,

	ElementType_SystemArray = 0x16, // System.Array type

	ElementType_Array           = 0x17,
	ElementType_SzArray         = 0x18,
	ElementType_ByRef           = 0x19,
	ElementType_Pointer         = 0x1A,
	ElementType_FunctionPointer = 0x1B,

}