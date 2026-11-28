using Novus.Imports;
using Novus.Imports.Attributes;

namespace UnitTest.TestTypes;

public unsafe class MyClass2
{

	public const string s =
		@"C:\Users\Deci\VSProjects\SandboxLibrary\x64\Release\SandboxLibrary.dll";

	[ImportUnmanaged(s, nameof(doSomething2), ImportType.Offset, Value = "1090")]
	public static readonly delegate* unmanaged<int, void> doSomething2;

	public static readonly RuntimeResource _rr;

	public void doSomething(int i)
		=> doSomething2(i);

	static MyClass2()
	{
		_rr = RuntimeResource.LoadModule(s, out _);
		_rr.LoadImports(typeof(MyClass2));
	}

}