namespace UnityEngine.Purchasing.WebshopService.Models;

[DataContract(Name = "ProblemDetail")]
[Preserve]
internal class ProblemDetail
{
	[CompilerGenerated]
	private readonly string <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Title>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Status>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <Detail>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Instance>k__BackingField; //Field offset: 0x30

	[DataMember(Name = "detail", EmitDefaultValue = False)]
	[Preserve]
	public string Detail
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "instance", EmitDefaultValue = False)]
	[Preserve]
	public string Instance
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "status", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public int Status
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[DataMember(Name = "title", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "type", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public ProblemDetail(string type, string title, int status, string detail = null, string instance = null) { }

	[CompilerGenerated]
	public string get_Detail() { }

	[CompilerGenerated]
	public string get_Instance() { }

	[CompilerGenerated]
	public int get_Status() { }

	[CompilerGenerated]
	public string get_Title() { }

	[CompilerGenerated]
	public string get_Type() { }

}
