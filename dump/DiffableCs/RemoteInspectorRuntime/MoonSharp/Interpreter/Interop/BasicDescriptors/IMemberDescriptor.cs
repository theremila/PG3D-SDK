namespace MoonSharp.Interpreter.Interop.BasicDescriptors;

internal interface IMemberDescriptor
{

	public bool IsStatic
	{
		 get { } //Length: 0
	}

	public MemberDescriptorAccess MemberAccess
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public bool get_IsStatic() { }

	public MemberDescriptorAccess get_MemberAccess() { }

	public string get_Name() { }

	public DynValue GetValue(Script script, object obj) { }

	public void SetValue(Script script, object obj, DynValue value) { }

}
