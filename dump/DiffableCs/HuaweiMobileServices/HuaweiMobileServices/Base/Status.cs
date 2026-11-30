namespace HuaweiMobileServices.Base;

public sealed class Status : JavaObjectWrapper
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public TaskCompletionSource<AndroidIntent> task; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal void <StartResolutionForResultAsync>b__0(AndroidIntent intent) { }

		internal void <StartResolutionForResultAsync>b__1(HMSException error) { }

	}

	private static readonly AndroidJavaClass sJavaBridge; //Field offset: 0x0
	private const string CLASS_NAME; //Field offset: 0x0
	public static readonly Status SUCCESS; //Field offset: 0x8
	public static readonly Status FAILURE; //Field offset: 0x10
	public static readonly Status MESSAGE_NOT_FOUND; //Field offset: 0x18
	public static readonly Status CORE_EXCEPTION; //Field offset: 0x20

	public bool Canceled
	{
		 get { } //Length: 103
	}

	public string ErrorString
	{
		 get { } //Length: 87
	}

	public bool Interrupted
	{
		 get { } //Length: 103
	}

	public AndroidPendingIntent Resolution
	{
		 get { } //Length: 103
	}

	public int StatusCode
	{
		 get { } //Length: 103
	}

	public string StatusMessage
	{
		 get { } //Length: 87
	}

	public bool Success
	{
		 get { } //Length: 103
	}

	private static Status() { }

	public Status(AndroidJavaObject javaObject) { }

	private Status(int paramInt) { }

	public bool get_Canceled() { }

	public string get_ErrorString() { }

	public bool get_Interrupted() { }

	public AndroidPendingIntent get_Resolution() { }

	public int get_StatusCode() { }

	public string get_StatusMessage() { }

	public bool get_Success() { }

	public bool HasResolution() { }

	public void StartResolutionForResult(Action<AndroidIntent> onSuccessListener, Action<HMSException> onFailureListener) { }

	public Task<AndroidIntent> StartResolutionForResultAsync() { }

}
