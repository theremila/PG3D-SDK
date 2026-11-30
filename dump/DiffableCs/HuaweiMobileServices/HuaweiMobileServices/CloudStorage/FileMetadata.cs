namespace HuaweiMobileServices.CloudStorage;

public class FileMetadata : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public FileMetadata Build() { }

	}


	public string Bucket
	{
		 get { } //Length: 103
	}

	public string CacheControl
	{
		 get { } //Length: 103
		 set { } //Length: 196
	}

	public string ContentDisposition
	{
		 get { } //Length: 103
		 set { } //Length: 196
	}

	public string ContentEncoding
	{
		 get { } //Length: 103
		 set { } //Length: 196
	}

	public string ContentLanguage
	{
		 get { } //Length: 103
		 set { } //Length: 196
	}

	public string ContentType
	{
		 get { } //Length: 103
		 set { } //Length: 196
	}

	public string CTime
	{
		 get { } //Length: 103
	}

	public IMap<String, String> CustomMetadata
	{
		 get { } //Length: 103
		 set { } //Length: 196
	}

	public string MTime
	{
		 get { } //Length: 103
	}

	public string Name
	{
		 get { } //Length: 103
	}

	public string Path
	{
		 get { } //Length: 103
	}

	public string SHA256Hash
	{
		 get { } //Length: 103
		 set { } //Length: 196
	}

	public long Size
	{
		 get { } //Length: 103
	}

	public StorageReference StorageReference
	{
		 get { } //Length: 103
	}

	public FileMetadata(AndroidJavaObject javaObject) { }

	public string get_Bucket() { }

	public string get_CacheControl() { }

	public string get_ContentDisposition() { }

	public string get_ContentEncoding() { }

	public string get_ContentLanguage() { }

	public string get_ContentType() { }

	public string get_CTime() { }

	public IMap<String, String> get_CustomMetadata() { }

	public string get_MTime() { }

	public string get_Name() { }

	public string get_Path() { }

	public string get_SHA256Hash() { }

	public long get_Size() { }

	public StorageReference get_StorageReference() { }

	public void set_CacheControl(string value) { }

	public void set_ContentDisposition(string value) { }

	public void set_ContentEncoding(string value) { }

	public void set_ContentLanguage(string value) { }

	public void set_ContentType(string value) { }

	public void set_CustomMetadata(IMap<String, String> value) { }

	public void set_SHA256Hash(string value) { }

}
