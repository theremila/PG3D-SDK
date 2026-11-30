namespace HuaweiMobileServices.Base;

internal class TaskPrimitive : AbstractTask<T>
{

	public virtual T Result
	{
		 get { } //Length: 121
	}

	public TaskPrimitive`1(AndroidJavaObject javaObject) { }

	public virtual ITask<T> AddOnSuccessListener(Action<T> onSuccessListener) { }

	public virtual T get_Result() { }

}
