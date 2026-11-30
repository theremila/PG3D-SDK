namespace HuaweiMobileServices.Drive;

internal class AccessMethodWrapper : AndroidJavaProxy
{
	private readonly Func<String> mListener; //Field offset: 0x20

	internal AccessMethodWrapper(Func<String> listener) { }

	public string RefreshToken() { }

}
