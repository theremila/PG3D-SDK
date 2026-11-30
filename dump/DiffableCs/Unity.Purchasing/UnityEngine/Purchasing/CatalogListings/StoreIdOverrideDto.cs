namespace UnityEngine.Purchasing.CatalogListings;

[DataContract]
[Nullable(0)]
[NullableContext(2)]
[Preserve]
internal class StoreIdOverrideDto
{
	[CompilerGenerated]
	private Nullable<CatalogStore> <Store>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Value>k__BackingField; //Field offset: 0x18

	[DataMember(Name = "store")]
	[Preserve]
	public Nullable<CatalogStore> Store
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[DataMember(Name = "value")]
	[Preserve]
	public string Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public StoreIdOverrideDto() { }

	[CompilerGenerated]
	public Nullable<CatalogStore> get_Store() { }

	[CompilerGenerated]
	public string get_Value() { }

	[CompilerGenerated]
	public void set_Store(Nullable<CatalogStore> value) { }

	[CompilerGenerated]
	public void set_Value(string value) { }

}
