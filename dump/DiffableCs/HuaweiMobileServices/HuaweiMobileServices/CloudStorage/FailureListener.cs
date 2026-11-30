namespace HuaweiMobileServices.CloudStorage;

internal class FailureListener : IOnFailureListener
{
	private readonly Action<HMSException> action; //Field offset: 0x10

	internal FailureListener(Action<HMSException> action) { }

	public override void onFailure(AndroidJavaObject javaException) { }

}
