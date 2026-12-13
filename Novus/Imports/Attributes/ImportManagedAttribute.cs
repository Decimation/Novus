using System;
using JetBrains.Annotations;

namespace Novus.Imports.Attributes;

/// <summary>
///     Describes an imported managed function.
///     The <see cref="ImportAttribute.Name" /> is the name of the managed function which is enclosed by
///     <see cref="Source" />.
/// </summary>
/// <remarks>For use with <seealso cref="RuntimeResource.LoadImports" /></remarks>
[MIU]
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class ImportManagedAttribute : ImportAttribute
{

	public ImportManagedAttribute(string sourceTypeName, string name) : this(Type.GetType(sourceTypeName), name) { }

	public ImportManagedAttribute(Type source, string name) : base(name)
	{
		Source = source;
		ImportType = ImportType.Reflection;
	}

	/// <summary>
	/// <see cref="ImportType"/>: <see cref="ImportType.Reflection" /> type
	/// </summary>
	public Type Source { get; set; }

}