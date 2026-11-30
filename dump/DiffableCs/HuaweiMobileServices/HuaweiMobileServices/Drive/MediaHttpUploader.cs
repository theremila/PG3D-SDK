namespace HuaweiMobileServices.Drive;

public class MediaHttpUploader : JavaObjectWrapper
{
	internal enum UploadState : int
	{
		NOT_STARTED = 0,
		INITIATION_STARTED = 1,
		INITIATION_COMPLETE = 2,
		MEDIA_IN_PROGRESS = 3,
		MEDIA_COMPLETE = 4,
	}


	public UploadState GetUploadState
	{
		 get { } //Length: 103
	}

	public double Progress
	{
		 get { } //Length: 103
	}

	public long TotalTimeRequired
	{
		 get { } //Length: 103
	}

	public MediaHttpUploader(AndroidJavaObject javaObject) { }

	public UploadState get_GetUploadState() { }

	public double get_Progress() { }

	public long get_TotalTimeRequired() { }

	public MediaHttpUploader SetDirectUploadEnabled(bool directUploadEnabled) { }

	public override MediaHttpUploader SetProgressListener(MediaHttpUploaderProgressListenerWrapper progressListener) { }

}
