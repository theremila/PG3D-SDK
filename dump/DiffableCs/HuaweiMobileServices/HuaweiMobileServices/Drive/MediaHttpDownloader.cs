namespace HuaweiMobileServices.Drive;

public class MediaHttpDownloader : JavaObjectWrapper
{
	internal enum DownloadState : int
	{
		NOT_STARTED = 0,
		MEDIA_IN_PROGRESS = 1,
		MEDIA_COMPLETE = 2,
	}

	public static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public override MediaHttpDownloaderProgressListenerWrapper GetProgressListener
	{
		 get { } //Length: 103
	}

	public override Nullable<Double> Progress
	{
		 get { } //Length: 177
	}

	public override Nullable<Int64> TotalTimeRequired
	{
		 get { } //Length: 177
	}

	private static MediaHttpDownloader() { }

	public MediaHttpDownloader(AndroidJavaObject javaObject) { }

	public override MediaHttpDownloaderProgressListenerWrapper get_GetProgressListener() { }

	public override Nullable<Double> get_Progress() { }

	public override Nullable<Int64> get_TotalTimeRequired() { }

	public MediaHttpDownloader SetContentRange(long var1, long var3) { }

	public override MediaHttpDownloader SetDirectDownloadEnabled(bool paramBoolean) { }

	public override MediaHttpDownloader SetProgressListener(MediaHttpDownloaderProgressListenerWrapper progressListener) { }

}
