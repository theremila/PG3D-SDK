namespace UnityEngine.Purchasing.CatalogListings;

[DataContract]
[Nullable(0)]
[NullableContext(2)]
[Preserve]
internal class ProductDetailDto
{
	[CompilerGenerated]
	private string <Language>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Title>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Subtitle>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Description>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private BadgeDto <Badge>k__BackingField; //Field offset: 0x30

	[DataMember(Name = "badge")]
	[Preserve]
	public BadgeDto Badge
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[DataMember(Name = "description")]
	[Preserve]
	public string Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[DataMember(Name = "language")]
	[Preserve]
	public string Language
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[DataMember(Name = "subtitle")]
	[Preserve]
	public string Subtitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[DataMember(Name = "title")]
	[Preserve]
	public string Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductDetailDto() { }

	[CompilerGenerated]
	public BadgeDto get_Badge() { }

	[CompilerGenerated]
	public string get_Description() { }

	[CompilerGenerated]
	public string get_Language() { }

	[CompilerGenerated]
	public string get_Subtitle() { }

	[CompilerGenerated]
	public string get_Title() { }

	[CompilerGenerated]
	public void set_Badge(BadgeDto value) { }

	[CompilerGenerated]
	public void set_Description(string value) { }

	[CompilerGenerated]
	public void set_Language(string value) { }

	[CompilerGenerated]
	public void set_Subtitle(string value) { }

	[CompilerGenerated]
	public void set_Title(string value) { }

}
