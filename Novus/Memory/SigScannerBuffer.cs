using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Microsoft;
using Novus.OS;
using Novus.Utilities;
using Novus.Memory;
using Novus.Runtime;

// ReSharper disable UnusedMember.Global

namespace Novus.Memory;

/// <summary>
/// Signature scanner
/// </summary>
/// <remarks>Domain: buffer (<see cref="Buffer"/>)</remarks>
public class SigScannerBuffer : SigScanner
{

	public byte[] Buffer { get; }

#region Constructors

	public SigScannerBuffer(ProcessModule module) : base(module)
	{
		Buffer = Address.ToArray(Size);
	}

	public SigScannerBuffer(Pointer<byte> ptr, nint size, byte[] buffer) : base(ptr, size)
	{
		Buffer = buffer;
	}

	public SigScannerBuffer(ProcessModule module, byte[] buffer) : this(module.BaseAddress, module.ModuleMemorySize, buffer) { }

	protected override byte this[nint i]
	{
		get => Buffer[i];
		set => Buffer[i] = value;
	}

#endregion

	public override string ToString()
	{
		return $"{base.ToString()}, {nameof(Buffer)}: {Buffer.Length}";
	}

}