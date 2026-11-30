namespace PuppeteerSharp;

internal class InternalQueryHandler
{
	[CompilerGenerated]
	private Func<IElementHandle, String, Task`1<IElementHandle>> <QueryOne>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Func<IElementHandle, String, WaitForSelectorOptions, Task`1<IElementHandle>> <WaitFor>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Func<IElementHandle, String, Task`1<IElementHandle[]>> <QueryAll>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Func<IElementHandle, String, Task`1<IJSHandle>> <QueryAllArray>k__BackingField; //Field offset: 0x28

	public Func<IElementHandle, String, Task`1<IElementHandle[]>> QueryAll
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Func<IElementHandle, String, Task`1<IJSHandle>> QueryAllArray
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Func<IElementHandle, String, Task`1<IElementHandle>> QueryOne
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Func<IElementHandle, String, WaitForSelectorOptions, Task`1<IElementHandle>> WaitFor
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public InternalQueryHandler() { }

	[CompilerGenerated]
	public void set_QueryAll(Func<IElementHandle, String, Task`1<IElementHandle[]>> value) { }

	[CompilerGenerated]
	public void set_QueryAllArray(Func<IElementHandle, String, Task`1<IJSHandle>> value) { }

	[CompilerGenerated]
	public void set_QueryOne(Func<IElementHandle, String, Task`1<IElementHandle>> value) { }

	[CompilerGenerated]
	public void set_WaitFor(Func<IElementHandle, String, WaitForSelectorOptions, Task`1<IElementHandle>> value) { }

}
