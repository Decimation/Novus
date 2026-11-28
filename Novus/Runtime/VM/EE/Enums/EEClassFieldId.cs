// Author: Deci | Project: Novus | Name: EEClassFieldId.cs
// Date: 2026/11/27 @ 23:11:16

// ReSharper disable InconsistentNaming
namespace Novus.Runtime.VM.EE.Enums;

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