namespace HuaweiMobileServices.Base;

internal abstract class AbstractTask : JavaObjectWrapper, ITask<T>
{

	public override bool Canceled
	{
		 get { } //Length: 113
	}

	public override bool Complete
	{
		 get { } //Length: 113
	}

	public override Exception Exception
	{
		 get { } //Length: 159
	}

	public abstract T Result
	{
		 get { } //Length: 0
	}

	public override bool Successful
	{
		 get { } //Length: 113
	}

	public AbstractTask`1(AndroidJavaObject javaObject) { }

	public override ITask<T> AddOnFailureListener(Action<HMSException> onFailureListener) { }

	public abstract ITask<T> AddOnSuccessListener(Action<T> onSuccessListener) { }

	public override Task<T> Async() { }

	public override bool get_Canceled() { }

	public override bool get_Complete() { }

	public override Exception get_Exception() { }

	public abstract T get_Result() { }

	public override bool get_Successful() { }

}
