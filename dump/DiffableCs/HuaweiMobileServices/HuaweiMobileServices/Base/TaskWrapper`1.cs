namespace HuaweiMobileServices.Base;

internal class TaskWrapper : AbstractTask<T>
{
	private readonly Func<AndroidJavaObject, T> mConverter; //Field offset: 0x0

	public virtual T Result
	{
		 get { } //Length: 140
	}

	internal TaskWrapper`1(AndroidJavaObject javaObject, Func<AndroidJavaObject, T> func) { }

	public virtual ITask<T> AddOnSuccessListener(Action<T> onSuccessListener) { }

	public virtual T get_Result() { }

}
