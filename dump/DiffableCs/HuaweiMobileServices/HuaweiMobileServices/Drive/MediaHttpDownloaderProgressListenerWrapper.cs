namespace HuaweiMobileServices.Drive;

public class MediaHttpDownloaderProgressListenerWrapper : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public MediaHttpDownloaderProgressListenerWrapper <>4__this; //Field offset: 0x10
		public MediaHttpDownloader downloader; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <ProgressChanged>b__0() { }

	}

	private readonly IMediaHttpDownloaderProgressListener mListener; //Field offset: 0x20

	public MediaHttpDownloaderProgressListenerWrapper(IMediaHttpDownloaderProgressListener listener) { }

	public void ProgressChanged(MediaHttpDownloader downloader) { }

}
