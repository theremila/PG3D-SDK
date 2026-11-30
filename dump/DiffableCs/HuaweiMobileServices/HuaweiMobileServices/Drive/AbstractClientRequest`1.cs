namespace HuaweiMobileServices.Drive;

public abstract class AbstractClientRequest : JavaObjectWrapper
{

	public AbstractClientRequest`1(AndroidJavaObject javaObject) { }

	public T Execute() { }

	public MediaHttpDownloader GetMediaHttpDownloader() { }

	public MediaHttpUploader GetMediaHttpUploader() { }

}
