namespace UnityEngine.Purchasing;

public class CatalogListing
{
	[CompilerGenerated]
	private readonly string <id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ProductDefinition <definition>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ProductMetadata <metadata>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <availableToPurchase>k__BackingField; //Field offset: 0x28

	public internal bool availableToPurchase
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal ProductDefinition definition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public string id
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public internal ProductMetadata metadata
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal CatalogListing(string catalogListingId, ProductDefinition definition, ProductMetadata metadata, bool availableToPurchase) { }

	[CompilerGenerated]
	public bool get_availableToPurchase() { }

	[CompilerGenerated]
	public ProductDefinition get_definition() { }

	[CompilerGenerated]
	public string get_id() { }

	[CompilerGenerated]
	public ProductMetadata get_metadata() { }

	[CompilerGenerated]
	internal void set_availableToPurchase(bool value) { }

	[CompilerGenerated]
	internal void set_definition(ProductDefinition value) { }

	[CompilerGenerated]
	internal void set_metadata(ProductMetadata value) { }

}
