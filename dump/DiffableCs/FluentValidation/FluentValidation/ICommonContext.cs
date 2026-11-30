namespace FluentValidation;

public interface ICommonContext
{

	public object InstanceToValidate
	{
		 get { } //Length: 0
	}

	public ICommonContext ParentContext
	{
		 get { } //Length: 0
	}

	public object PropertyValue
	{
		 get { } //Length: 0
	}

	public object get_InstanceToValidate() { }

	public ICommonContext get_ParentContext() { }

	public object get_PropertyValue() { }

}
