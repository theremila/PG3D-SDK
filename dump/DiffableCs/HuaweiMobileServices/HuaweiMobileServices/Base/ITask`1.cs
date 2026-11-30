namespace HuaweiMobileServices.Base;

public interface ITask
{

	public bool Canceled
	{
		 get { } //Length: 0
	}

	public bool Complete
	{
		 get { } //Length: 0
	}

	public Exception Exception
	{
		 get { } //Length: 0
	}

	public T Result
	{
		 get { } //Length: 0
	}

	public bool Successful
	{
		 get { } //Length: 0
	}

	public ITask<T> AddOnFailureListener(Action<HMSException> onFailureListener) { }

	public ITask<T> AddOnSuccessListener(Action<T> onSuccessListener) { }

	public Task<T> Async() { }

	public bool get_Canceled() { }

	public bool get_Complete() { }

	public Exception get_Exception() { }

	public T get_Result() { }

	public bool get_Successful() { }

}
