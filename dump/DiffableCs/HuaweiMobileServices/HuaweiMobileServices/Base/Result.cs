namespace HuaweiMobileServices.Base;

public abstract class Result : JavaObjectWrapper
{

	public override Status Status
	{
		 get { } //Length: 103
	}

	public Result(AndroidJavaObject javaObject) { }

	public override Status get_Status() { }

}
