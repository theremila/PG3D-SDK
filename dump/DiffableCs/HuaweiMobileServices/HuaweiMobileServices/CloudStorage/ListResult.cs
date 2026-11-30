namespace HuaweiMobileServices.CloudStorage;

public class ListResult : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public ListResult Build() { }

	}


	public IList<StorageReference> DirList
	{
		 get { } //Length: 103
	}

	public IList<StorageReference> FileList
	{
		 get { } //Length: 103
	}

	public string PageMarker
	{
		 get { } //Length: 103
	}

	public ListResult(AndroidJavaObject javaObject) { }

	public IList<StorageReference> get_DirList() { }

	public IList<StorageReference> get_FileList() { }

	public string get_PageMarker() { }

}
