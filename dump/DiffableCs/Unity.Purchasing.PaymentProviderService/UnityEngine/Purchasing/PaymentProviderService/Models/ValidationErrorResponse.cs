namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "validation-error-response")]
[Preserve]
internal class ValidationErrorResponse
{
	[CompilerGenerated]
	private readonly string <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Title>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Status>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <Code>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly string <Detail>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Instance>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly List<ValidationErrorBody> <Errors>k__BackingField; //Field offset: 0x38

	[DataMember(Name = "code", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public int Code
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[DataMember(Name = "detail", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string Detail
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "errors", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public List<ValidationErrorBody> Errors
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
	public ValidationErrorResponse(string type, string title, int status, int code, string detail, List<ValidationErrorBody> errors, string instance = null) { }

	[CompilerGenerated]
	public int get_Code() { }

	[CompilerGenerated]
	public string get_Detail() { }

	[CompilerGenerated]
	public List<ValidationErrorBody> get_Errors() { }

	[CompilerGenerated]
	public string get_Instance() { }

	[CompilerGenerated]
	public int get_Status() { }

	[CompilerGenerated]
	public string get_Title() { }

	[CompilerGenerated]
	public string get_Type() { }

}
