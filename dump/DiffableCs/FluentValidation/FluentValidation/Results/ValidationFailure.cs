namespace FluentValidation.Results;

public class ValidationFailure
{
	[CompilerGenerated]
	private string <PropertyName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <ErrorMessage>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private object <AttemptedValue>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private object <CustomState>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Severity <Severity>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <ErrorCode>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Object[] <FormattedMessageArguments>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Dictionary<String, Object> <FormattedMessagePlaceholderValues>k__BackingField; //Field offset: 0x48

	public object AttemptedValue
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public object CustomState
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string ErrorCode
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string ErrorMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Object[] FormattedMessageArguments
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Dictionary<String, Object> FormattedMessagePlaceholderValues
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string PropertyName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Severity Severity
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private ValidationFailure() { }

	public ValidationFailure(string propertyName, string errorMessage) { }

	public ValidationFailure(string propertyName, string errorMessage, object attemptedValue) { }

	[CompilerGenerated]
	public string get_ErrorMessage() { }

	[CompilerGenerated]
	public string get_PropertyName() { }

	[CompilerGenerated]
	public void set_AttemptedValue(object value) { }

	[CompilerGenerated]
	public void set_CustomState(object value) { }

	[CompilerGenerated]
	public void set_ErrorCode(string value) { }

	[CompilerGenerated]
	public void set_ErrorMessage(string value) { }

	[CompilerGenerated]
	public void set_FormattedMessageArguments(Object[] value) { }

	[CompilerGenerated]
	public void set_FormattedMessagePlaceholderValues(Dictionary<String, Object> value) { }

	[CompilerGenerated]
	public void set_PropertyName(string value) { }

	[CompilerGenerated]
	public void set_Severity(Severity value) { }

	public virtual string ToString() { }

}
