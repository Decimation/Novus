// Author: Deci | Project: Novus | Name: ResourceImportLoadOptions.cs
// Date: 2026/08/30 @ 23:08:16

// ReSharper disable UnusedMember.Global

namespace Novus.Imports;

/// <summary>
/// Options for <see cref="RuntimeResource"/>
/// </summary>
[Flags]
public enum ResourceImportLoadOptions
{

	None = 0,

	/// <summary>
	/// Throws an exception when encountering an import error
	/// </summary>
	ThrowOnImportError = 1 << 0,

	/// <summary>
	/// Invokes <see cref="RuntimeResource.Unload"/> on every imported type upon <see cref="RuntimeResource.Dispose"/>
	/// </summary>
	UnloadAllOnDispose = 1 << 1,

	/// <summary>
	/// Writes <c>default</c> to all imported members upon <see cref="RuntimeResource.Unload"/>
	/// </summary>
	WriteDefaultOnUnload = 1 << 2,

	/// <summary>
	/// Writes <c>null</c> when encountering an import error
	/// </summary>
	UseNullOnError = 1 << 3,

}