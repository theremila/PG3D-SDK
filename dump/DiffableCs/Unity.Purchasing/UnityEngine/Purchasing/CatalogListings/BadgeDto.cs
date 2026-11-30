namespace UnityEngine.Purchasing.CatalogListings;

[DataContract]
[Nullable(0)]
[NullableContext(2)]
[Preserve]
internal class BadgeDto
{
	[CompilerGenerated]
	private string <Text>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <ImageUrl>k__BackingField; //Field offset: 0x18

	[DataMember(Name = "imageUrl")]
	[Preserve]
	public string ImageUrl
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[DataMember(Name = "text")]
	[Preserve]
	public string Text
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public BadgeDto() { }

	[CompilerGenerated]
	public string get_ImageUrl() { }

	[CompilerGenerated]
	public string get_Text() { }

	[CompilerGenerated]
	public void set_ImageUrl(string value) { }

	[CompilerGenerated]
	public void set_Text(string value) { }

}
