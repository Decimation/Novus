using System.Runtime.InteropServices;
using Novus.Imports;
using Novus.Imports.Attributes;
using Novus.Runtime.VM.EE.Enums;
using Novus.Win32;

// ReSharper disable UnusedMember.Global
// ReSharper disable UnassignedGetOnlyAutoProperty
// ReSharper disable InconsistentNaming

namespace Novus.Runtime.VM.EE;

[NativeStructure]
[StructLayout(LayoutKind.Sequential)]
public unsafe struct EEClassLayoutInfo
{

	internal LayoutType LayoutType { get; set; }

	internal byte ManagedLargestAlignReqOfAll { get; set; }

	internal LayoutFlags Flags { get; set; }

	internal byte PackingSize { get; set; }

}

public enum LayoutType : byte
{

	Auto = 0, // Make sure Auto is the default value as the default-constructed value represents the "auto layout" case
	Sequential,
	Explicit,
	CStruct,
	CUnion

}