// Author: Deci | Project: Novus | Name: SigScanner.cs
// Date: 2026/11/27 @ 23:11:33

using Novus.Runtime;
using Novus.Utilities;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Novus.Memory;

/// <summary>
///     Signature scanner.
/// <a href="https://wiki.alliedmods.net/Signature_scanning">Signature scanning</a>
/// </summary>
/// <remarks>
/// <p/>
/// Uses IDA signature format
/// Domain: in-process
/// </remarks>
public class SigScanner
{

	/*
	 * Signature scanning
	 *
	 * https://wiki.alliedmods.net/Signature_scanning
	 * https://archive.vn/lGmyp
	 * https://archive.vn/M6hUN
	 * https://archive.vn/A1yEs
	 * https://github.com/alliedmodders/sourcemod/blob/master/tools/ida_scripts/makesig.idc
	 *
	 * Other implementations:
	 * https://github.com/LiveSplit/LiveSplit/blob/master/LiveSplit/LiveSplit.Core/ComponentUtil/SignatureScanner.cs
	 * https://github.com/LiveSplit/LiveSplit/blob/master/LiveSplit/LiveSplit.Core/ComponentUtil/ProcessExtensions.cs
	 *
	 * https://github.com/Zer0Mem0ry/SignatureScanner
	 */


	protected const string UNKNOWN_STR  = "?";
	protected const byte   UNKNOWN_BYTE = 0x0;

	[CBN]
	public ProcessModule Module { get; }

	[MNNW(true, nameof(Module))]
	public bool HasModule => Module != null;

	/// <summary>
	/// Module pointer
	/// </summary>
	public Pointer<byte> Address { get; }

	/// <summary>
	/// Module size
	/// </summary>
	public nint Size { get; }

	protected virtual byte this[nint i]
	{
		get => Address[i];
		set => Address[i] = value;
	}

	public SigScanner(ProcessModule module) : this(module.BaseAddress, module.ModuleMemorySize)
	{
		Module = module;
	}

	public SigScanner(Pointer<byte> ptr, nint size)
	{
		Size    = size;
		Address = ptr;
	}

	public static Pointer<byte>[] ScanProcess(Process p, string sig) => ScanProcess(p, ParseSignature(sig));

	public static Pointer<byte>[] ScanProcess(Process p, byte[] sig)
	{
		var pointers = p.GetModules().SelectMany(procMod =>
		{
			var ss = new SigScanner(procMod);

			var px = ss.FindSignatures(sig);

			return px;

		}).ToArray();

		return pointers;
	}

	public static SigScanner FromProcessModule(Process proc, ProcessModule module)
	{
		if (!OperatingSystem.IsWindows()) {
			throw new PlatformNotSupportedException();
		}

		if (proc == Process.GetCurrentProcess()) {
			return new SigScanner(module);
		}

		var ptr    = module.BaseAddress;
		var size   = module.ModuleMemorySize;
		var buffer = Mem.ReadProcessMemory(proc, ptr, (nint) size);
		
		return new SigScannerBuffer(module, buffer.ToArray());
	}

	protected bool PatternCheck(nint nOffset, byte[] arrPattern)
	{
		int l = arrPattern.Length;

		for (int i = 0; i < l; i++) {
			if (arrPattern[i] == UNKNOWN_BYTE)
				continue;

			if (arrPattern[i] != this[(int) (nOffset + i)])
				return false;
		}

		return true;
	}

	/// <summary>
	/// Parses a <see cref="byte"/> array signature in the following format:<para />
	/// <c>X1 X2 Xn...</c> format where <c>X</c> is an unsigned byte value<br />
	/// <c>?</c> indicates wildcard<br />
	/// Space delimited
	/// </summary>
	public static byte[] ParseSignature(string pattern)
	{
		//todo: Convert.To/FromHexString
		string[] strByteArr = pattern.Split(' ');

		var patternBytes = new byte[strByteArr.Length];

		for (int i = 0; i < strByteArr.Length; i++) {
			patternBytes[i] = strByteArr[i] == UNKNOWN_STR
				                  ? UNKNOWN_BYTE
				                  : Byte.Parse(strByteArr[i], NumberStyles.HexNumber);
		}

		return patternBytes;
	}

	public Pointer<byte> FindSignature(string pattern)
		=> FindSignature(ParseSignature(pattern));

	/// <summary>
	/// Searches for the location of a signature within the module
	/// </summary>
	/// <param name="pattern">Signature</param>
	/// <returns>Address of the located signature; <see cref="Mem.Nullptr"/> if the signature was not found</returns>
	public Pointer<byte> FindSignature(byte[] pattern)
		=> FindSignatures(pattern).FirstOrDefault();

	public IEnumerable<Pointer<byte>> FindSignatures(byte[] pattern)
	{
		var b = pattern[0];

		for (int i = 0; i < Size; i++) {
			if (this[i] != b)
				continue;

			if (PatternCheck(i, pattern)) {
				Pointer<byte> p = Address + i;

				yield return p;
			}
		}

	}

	public override string ToString()
	{
		return $"{nameof(Address)}: {Address}, {nameof(Size)}: {Size}, {nameof(Module)}: {Module}";
	}

}