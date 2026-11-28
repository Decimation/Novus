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

	protected override byte this[nint i]
	{
		get => Buffer[i];
		set => Buffer[i] = value;
	}

#endregion

	/*public Pointer<byte> FindSignature(byte[] pattern)
	{
		var span = Buffer.Span;
		int l    = Buffer.Length;
		var b    = pattern[0];

		for (int i = 0; i < l; i++) {
			if (span[i] != b)
				continue;

			if (PatternCheck(i, pattern)) {
				Pointer<byte> p = Address + i;

				return p;
			}
		}

		return Mem.Nullptr;
	}*/

}