namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "validation-error-body")]
[Preserve]
internal class ValidationErrorBody
{
	[CompilerGenerated]
	private readonly string <Field>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly List<String> <Messages>k__BackingField; //Field offset: 0x18

	[DataMember(Name = "field", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string Field
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "messages", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public List<String> Messages
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public ValidationErrorBody(string field, List<String> messages) { }

	[CompilerGenerated]
	public string get_Field() { }

	[CompilerGenerated]
	public List<String> get_Messages() { }

}
