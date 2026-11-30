namespace HuaweiMobileServices.CloudStorage;

internal class OnProgressListener : AndroidJavaProxy
{
	private readonly IOnProgressListener<TResult> onProgressListener; //Field offset: 0x0

	public OnProgressListener`1(IOnProgressListener<TResult> onProgress) { }

	public void OnProgress(TResult timePointState) { }

}
