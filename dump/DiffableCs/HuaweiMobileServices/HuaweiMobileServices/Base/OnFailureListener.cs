namespace HuaweiMobileServices.Base;

internal class OnFailureListener : AndroidJavaProxy
{
	private readonly IOnFailureListener onFailureListener; //Field offset: 0x20

	internal OnFailureListener(IOnFailureListener onFailureListener) { }

	public void onFailure(AndroidJavaObject javaException) { }

}
