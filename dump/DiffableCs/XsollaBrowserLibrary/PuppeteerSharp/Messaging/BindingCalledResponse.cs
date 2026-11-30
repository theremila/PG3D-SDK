namespace PuppeteerSharp.Messaging;

internal class BindingCalledResponse
{
	public class BindingCalledResponsePayload
	{
		[CompilerGenerated]
		private string <Type>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private string <Name>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private JToken[] <Args>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private int <Seq>k__BackingField; //Field offset: 0x28

		public JToken[] Args
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public string Name
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public int Seq
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public string Type
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		[CompilerGenerated]
		public JToken[] get_Args() { }

		[CompilerGenerated]
		public string get_Name() { }

		[CompilerGenerated]
		public int get_Seq() { }

		[CompilerGenerated]
		public string get_Type() { }

	}

	[CompilerGenerated]
	private int <ExecutionContextId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private BindingCalledResponsePayload <BindingPayload>k__BackingField; //Field offset: 0x18

	public BindingCalledResponsePayload BindingPayload
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int ExecutionContextId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[CompilerGenerated]
	public BindingCalledResponsePayload get_BindingPayload() { }

	[CompilerGenerated]
	public int get_ExecutionContextId() { }

}
