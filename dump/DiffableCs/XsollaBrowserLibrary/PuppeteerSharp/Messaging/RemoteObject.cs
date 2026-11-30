namespace PuppeteerSharp.Messaging;

internal class RemoteObject
{
	[CompilerGenerated]
	private RemoteObjectType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private RemoteObjectSubtype <Subtype>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private string <ObjectId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <UnserializableValue>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private JToken <Value>k__BackingField; //Field offset: 0x28

	public string ObjectId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RemoteObjectSubtype Subtype
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public RemoteObjectType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public string UnserializableValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public JToken Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public string get_ObjectId() { }

	[CompilerGenerated]
	public RemoteObjectSubtype get_Subtype() { }

	[CompilerGenerated]
	public RemoteObjectType get_Type() { }

	[CompilerGenerated]
	public string get_UnserializableValue() { }

	[CompilerGenerated]
	public JToken get_Value() { }

}
