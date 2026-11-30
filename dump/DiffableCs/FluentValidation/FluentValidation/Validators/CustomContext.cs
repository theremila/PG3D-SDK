namespace FluentValidation.Validators;

public class CustomContext : ICommonContext
{
	private PropertyValidatorContext _context; //Field offset: 0x10
	private List<ValidationFailure> _failures; //Field offset: 0x18

	internal IEnumerable<ValidationFailure> Failures
	{
		internal get { } //Length: 5
	}

	private override ICommonContext FluentValidation.ICommonContext.ParentContext
	{
		private get { } //Length: 27
	}

	public override object InstanceToValidate
	{
		 get { } //Length: 76
	}

	public IValidationContext ParentContext
	{
		 get { } //Length: 27
	}

	public string PropertyName
	{
		 get { } //Length: 27
	}

	public override object PropertyValue
	{
		 get { } //Length: 74
	}

	public CustomContext(PropertyValidatorContext context) { }

	public void AddFailure(string propertyName, string errorMessage) { }

	public void AddFailure(string errorMessage) { }

	public void AddFailure(ValidationFailure failure) { }

	private override ICommonContext FluentValidation.ICommonContext.get_ParentContext() { }

	internal IEnumerable<ValidationFailure> get_Failures() { }

	public override object get_InstanceToValidate() { }

	public IValidationContext get_ParentContext() { }

	public string get_PropertyName() { }

	public override object get_PropertyValue() { }

}
