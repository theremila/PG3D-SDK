namespace BestHTTP.Caching;

public class HTTPCacheFileInfo : IComparable<HTTPCacheFileInfo>
{
	[CompilerGenerated]
	private Uri <Uri>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DateTime <LastAccess>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <BodyLength>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <ETag>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <LastModified>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private DateTime <Expires>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private long <Age>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private long <MaxAge>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private DateTime <Date>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <MustRevalidate>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private DateTime <Received>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private string <ConstructedPath>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private ulong <MappedNameIDX>k__BackingField; //Field offset: 0x70

	private long Age
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public int BodyLength
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private string ConstructedPath
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private DateTime Date
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	private string ETag
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private DateTime Expires
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	internal DateTime LastAccess
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 5
	}

	private string LastModified
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal ulong MappedNameIDX
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 5
	}

	private long MaxAge
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	private bool MustRevalidate
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private DateTime Received
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	internal Uri Uri
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal HTTPCacheFileInfo(Uri uri, BinaryReader reader, int version) { }

	internal HTTPCacheFileInfo(Uri uri, DateTime lastAcces, int bodyLength) { }

	internal HTTPCacheFileInfo(Uri uri) { }

	public override int CompareTo(HTTPCacheFileInfo other) { }

	internal void Delete() { }

	[CompilerGenerated]
	private long get_Age() { }

	[CompilerGenerated]
	public int get_BodyLength() { }

	[CompilerGenerated]
	private string get_ConstructedPath() { }

	[CompilerGenerated]
	private DateTime get_Date() { }

	[CompilerGenerated]
	private string get_ETag() { }

	[CompilerGenerated]
	private DateTime get_Expires() { }

	[CompilerGenerated]
	internal DateTime get_LastAccess() { }

	[CompilerGenerated]
	private string get_LastModified() { }

	[CompilerGenerated]
	internal ulong get_MappedNameIDX() { }

	[CompilerGenerated]
	private long get_MaxAge() { }

	[CompilerGenerated]
	private bool get_MustRevalidate() { }

	[CompilerGenerated]
	private DateTime get_Received() { }

	[CompilerGenerated]
	internal Uri get_Uri() { }

	public Stream GetBodyStream(out int length) { }

	public string GetPath() { }

	internal Stream GetSaveStream(HTTPResponse response) { }

	public bool IsExists() { }

	internal HTTPResponse ReadResponseTo(HTTPRequest request) { }

	private void Reset() { }

	internal void SaveTo(BinaryWriter writer) { }

	[CompilerGenerated]
	private void set_Age(long value) { }

	[CompilerGenerated]
	public void set_BodyLength(int value) { }

	[CompilerGenerated]
	private void set_ConstructedPath(string value) { }

	[CompilerGenerated]
	private void set_Date(DateTime value) { }

	[CompilerGenerated]
	private void set_ETag(string value) { }

	[CompilerGenerated]
	private void set_Expires(DateTime value) { }

	[CompilerGenerated]
	internal void set_LastAccess(DateTime value) { }

	[CompilerGenerated]
	private void set_LastModified(string value) { }

	[CompilerGenerated]
	internal void set_MappedNameIDX(ulong value) { }

	[CompilerGenerated]
	private void set_MaxAge(long value) { }

	[CompilerGenerated]
	private void set_MustRevalidate(bool value) { }

	[CompilerGenerated]
	private void set_Received(DateTime value) { }

	[CompilerGenerated]
	internal void set_Uri(Uri value) { }

	private void SetUpCachingValues(HTTPResponse response) { }

	internal void SetUpRevalidationHeaders(HTTPRequest request) { }

	internal void Store(HTTPResponse response) { }

	internal bool WillExpireInTheFuture() { }

}
