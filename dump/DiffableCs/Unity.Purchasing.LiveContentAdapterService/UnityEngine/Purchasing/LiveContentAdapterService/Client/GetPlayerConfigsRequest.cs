namespace UnityEngine.Purchasing.LiveContentAdapterService.Client;

[Preserve]
internal class GetPlayerConfigsRequest : ClientApiBaseRequest
{
	[CompilerGenerated]
	private readonly Nullable<Int64> <Page>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Nullable<Int64> <Limit>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <Path>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <Schema>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Next>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <After>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Nullable<Boolean> <Start>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly string <Metadata>k__BackingField; //Field offset: 0x58
	private string PathAndQueryParams; //Field offset: 0x60

	[Preserve]
	public string After
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public Nullable<Int64> Limit
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	[Preserve]
	public string Metadata
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public string Next
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public Nullable<Int64> Page
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	[Preserve]
	public string Path
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public string Schema
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public Nullable<Boolean> Start
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public GetPlayerConfigsRequest(Nullable<Int64> page = null, Nullable<Int64> limit = null, string path = null, string schema = null, string next = null, string after = null, Nullable<Boolean> start = null, string metadata = null) { }

	[CompilerGenerated]
	public string get_After() { }

	[CompilerGenerated]
	public Nullable<Int64> get_Limit() { }

	[CompilerGenerated]
	public string get_Metadata() { }

	[CompilerGenerated]
	public string get_Next() { }

	[CompilerGenerated]
	public Nullable<Int64> get_Page() { }

	[CompilerGenerated]
	public string get_Path() { }

	[CompilerGenerated]
	public string get_Schema() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_Start() { }

}
