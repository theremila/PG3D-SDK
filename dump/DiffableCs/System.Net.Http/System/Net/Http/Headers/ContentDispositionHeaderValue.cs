namespace System.Net.Http.Headers;

public class ContentDispositionHeaderValue : ICloneable
{
	private string dispositionType; //Field offset: 0x10
	private List<NameValueHeaderValue> parameters; //Field offset: 0x18

	public string DispositionType
	{
		 set { } //Length: 52
	}

	public string FileName
	{
		 set { } //Length: 93
	}

	public string FileNameStar
	{
		 set { } //Length: 93
	}

	public string Name
	{
		 set { } //Length: 93
	}

	public ICollection<NameValueHeaderValue> Parameters
	{
		 get { } //Length: 123
	}

	private ContentDispositionHeaderValue() { }

	public ContentDispositionHeaderValue(string dispositionType) { }

	protected ContentDispositionHeaderValue(ContentDispositionHeaderValue source) { }

	private static string EncodeBase64Value(string value) { }

	private static string EncodeRFC5987(string value) { }

	public virtual bool Equals(object obj) { }

	public ICollection<NameValueHeaderValue> get_Parameters() { }

	public virtual int GetHashCode() { }

	public void set_DispositionType(string value) { }

	public void set_FileName(string value) { }

	public void set_FileNameStar(string value) { }

	public void set_Name(string value) { }

	private void SetValue(string key, string value) { }

	private override object System.ICloneable.Clone() { }

	public virtual string ToString() { }

	public static bool TryParse(string input, out ContentDispositionHeaderValue parsedValue) { }

}
