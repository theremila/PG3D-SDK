namespace HuaweiMobileServices.CloudStorage;

public class StorageTask : JavaObjectWrapper
{
	public class ErrorResult : AndroidJavaProxy
	{
		private readonly IErrorResult<TResult> errorResult; //Field offset: 0x0

		public ErrorResult(IErrorResult<TResult> errorResult) { }

		public Exception getError() { }

	}

	internal interface IErrorResult
	{

		public AndroidJavaObject getError() { }

	}

	internal class TimePointStateBase : JavaObjectWrapper, IErrorResult<TResult>
	{

		public TimePointStateBase(AndroidJavaObject javaObject) { }

		public TimePointStateBase(Exception error) { }

		public override AndroidJavaObject getError() { }

		public Exception GetError() { }

		public StorageReference GetStorage() { }

		public StorageTask<TResult> GetTask() { }

	}


	public StorageTask`1(AndroidJavaObject javaObject) { }

	public StorageTask<TResult> AddOnFailureListener(Action<HMSException> action) { }

	public StorageTask<TResult> AddOnSuccessListener(Action<AndroidJavaObject> action) { }

	public bool Cancel() { }

	public Exception GetException() { }

	public TResult GetResult() { }

	public TResult GetTimePointState() { }

	public bool IsCanceled() { }

	public bool IsComplete() { }

	public bool IsInProgress() { }

	public bool IsPaused() { }

	public bool IsSuccessful() { }

	public bool Pause() { }

	public bool Resume() { }

	public void SetException(HMSException exception) { }

	public void SetResult(TResult result) { }

}
