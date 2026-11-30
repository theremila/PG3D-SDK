namespace HuaweiMobileServices.Base;

internal class OnSuccessListenerWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public OnSuccessListenerWrapper<T> <>4__this; //Field offset: 0x0
		public T result; //Field offset: 0x0

		public <>c__DisplayClass2_0() { }

		internal void <onSuccess>b__0() { }

	}

	protected readonly Action<T> mListener; //Field offset: 0x0

	public OnSuccessListenerWrapper`1(Action<T> listener) { }

	public void onSuccess(T result) { }

}
