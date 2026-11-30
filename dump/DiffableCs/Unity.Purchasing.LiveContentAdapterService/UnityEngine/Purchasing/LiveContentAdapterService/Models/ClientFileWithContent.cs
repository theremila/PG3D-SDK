namespace UnityEngine.Purchasing.LiveContentAdapterService.Models;

[DataContract(Name = "clientFileWithContent")]
[Preserve]
internal class ClientFileWithContent
{
	[CompilerGenerated]
	private readonly Dictionary<String, IDeserializable> <Content>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <ContentHash>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <ContentSize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Path>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly List<String> <Schemas>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly List<String> <VariantTag>k__BackingField; //Field offset: 0x40

	[DataMember(Name = "content", IsRequired = True, EmitDefaultValue = True)]
	[JsonConverter(typeof(JsonObjectCollectionConverter))]
	[Preserve]
	public Dictionary<String, IDeserializable> Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "contentHash", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string ContentHash
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "contentSize", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public long ContentSize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "id", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "path", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string Path
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "schemas", EmitDefaultValue = False)]
	[Preserve]
	public List<String> Schemas
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "variantTag", EmitDefaultValue = False)]
	[Preserve]
	public List<String> VariantTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public ClientFileWithContent(Dictionary<String, Object> content, string contentHash, long contentSize, string id, string path, List<String> schemas = null, List<String> variantTag = null) { }

	[CompilerGenerated]
	public Dictionary<String, IDeserializable> get_Content() { }

	[CompilerGenerated]
	public string get_ContentHash() { }

	[CompilerGenerated]
	public long get_ContentSize() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public string get_Path() { }

	[CompilerGenerated]
	public List<String> get_Schemas() { }

	[CompilerGenerated]
	public List<String> get_VariantTag() { }

}
