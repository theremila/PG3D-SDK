namespace UnityEngine.Purchasing.LiveContentAdapterService.Models;

[DataContract(Name = "clientFile")]
[Preserve]
internal class ClientFile
{
	[CompilerGenerated]
	private readonly string <ContentHash>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <ContentSize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <ContentType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <ContentUri>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <Path>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ResourceType <Type>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly List<String> <VariantTag>k__BackingField; //Field offset: 0x48

	[DataMember(Name = "contentHash", EmitDefaultValue = False)]
	[Preserve]
	public string ContentHash
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "contentSize", EmitDefaultValue = False)]
	[Preserve]
	public long ContentSize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "contentType", EmitDefaultValue = False)]
	[Preserve]
	public string ContentType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "contentUri", EmitDefaultValue = False)]
	[Preserve]
	public string ContentUri
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "id", EmitDefaultValue = False)]
	[Preserve]
	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "path", EmitDefaultValue = False)]
	[Preserve]
	public string Path
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "type", EmitDefaultValue = False)]
	[JsonConverter(typeof(StringEnumConverter))]
	[Preserve]
	public ResourceType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[DataMember(Name = "variantTag", EmitDefaultValue = False)]
	[Preserve]
	public List<String> VariantTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public ClientFile(string contentHash = null, long contentSize = 0, string contentType = null, string contentUri = null, string id = null, string path = null, ResourceType type = 0, List<String> variantTag = null) { }

	[CompilerGenerated]
	public string get_ContentHash() { }

	[CompilerGenerated]
	public long get_ContentSize() { }

	[CompilerGenerated]
	public string get_ContentType() { }

	[CompilerGenerated]
	public string get_ContentUri() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public string get_Path() { }

	[CompilerGenerated]
	public ResourceType get_Type() { }

	[CompilerGenerated]
	public List<String> get_VariantTag() { }

}
