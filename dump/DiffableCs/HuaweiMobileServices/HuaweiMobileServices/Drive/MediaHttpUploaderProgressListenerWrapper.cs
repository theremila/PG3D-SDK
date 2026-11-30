namespace HuaweiMobileServices.Drive;

public class MediaHttpUploaderProgressListenerWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public MediaHttpUploaderProgressListenerWrapper <>4__this; //Field offset: 0x10
		public AndroidJavaObject uploader; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <progressChanged>b__0() { }

	}

	private readonly IMediaHttpUploaderProgressListener mListener; //Field offset: 0x20

	public MediaHttpUploaderProgressListenerWrapper(IMediaHttpUploaderProgressListener listener) { }

	public void progressChanged(AndroidJavaObject uploader) { }

}
