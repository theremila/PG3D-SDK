namespace BestHTTP.Forms;

public class HTTPFormBase
{
	private const int LongLength; //Field offset: 0x0
	[CompilerGenerated]
	private List<HTTPFieldData> <Fields>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsChanged>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <HasBinary>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private bool <HasLongValue>k__BackingField; //Field offset: 0x1A

	public List<HTTPFieldData> Fields
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool HasBinary
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool HasLongValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsEmpty
	{
		 get { } //Length: 69
	}

	public HTTPFormBase() { }

	public void AddBinaryData(string fieldName, Byte[] content, string fileName, string mimeType) { }

	public void AddBinaryData(string fieldName, Byte[] content, string fileName) { }

	public void AddBinaryData(string fieldName, Byte[] content) { }

	public void AddField(string fieldName, string value, Encoding e) { }

	public void AddField(string fieldName, string value) { }

	public override void CopyFrom(HTTPFormBase fields) { }

	[CompilerGenerated]
	public List<HTTPFieldData> get_Fields() { }

	[CompilerGenerated]
	public bool get_HasBinary() { }

	[CompilerGenerated]
	public bool get_HasLongValue() { }

	[CompilerGenerated]
	public bool get_IsChanged() { }

	public bool get_IsEmpty() { }

	public override Byte[] GetData() { }

	public override void PrepareRequest(HTTPRequest request) { }

	[CompilerGenerated]
	public void set_Fields(List<HTTPFieldData> value) { }

	[CompilerGenerated]
	protected void set_HasBinary(bool value) { }

	[CompilerGenerated]
	protected void set_HasLongValue(bool value) { }

	[CompilerGenerated]
	protected void set_IsChanged(bool value) { }

}
