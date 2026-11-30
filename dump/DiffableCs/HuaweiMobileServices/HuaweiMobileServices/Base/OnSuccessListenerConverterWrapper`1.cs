namespace HuaweiMobileServices.Base;

internal class OnSuccessListenerConverterWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public OnSuccessListenerConverterWrapper<T> <>4__this; //Field offset: 0x0
		public T convertedResult; //Field offset: 0x0

		public <>c__DisplayClass3_0() { }

		internal void <onSuccess>b__0() { }

	}

	protected readonly Action<T> mListener; //Field offset: 0x0
	private readonly Func<AndroidJavaObject, T> mConverter; //Field offset: 0x0

	public OnSuccessListenerConverterWrapper`1(Action<T> listener, Func<AndroidJavaObject, T> func) { }

	public void onSuccess(AndroidJavaObject result) { }

}
