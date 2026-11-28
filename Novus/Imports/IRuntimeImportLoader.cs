// Author: Deci | Project: Novus | Name: IRuntimeImportLoader.cs
// Date: 2026/11/08 @ 00:11:59

using Novus.Imports.Attributes;
using Novus.Memory;

namespace Novus.Imports;

// TODO: WIP

public interface IRuntimeImportLoader
{

	ImportType Type { get; }

	Pointer<byte> GetImport(ImportAttribute import);

}