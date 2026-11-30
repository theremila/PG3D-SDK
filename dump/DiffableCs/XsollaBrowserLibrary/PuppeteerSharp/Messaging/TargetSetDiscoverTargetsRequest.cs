namespace PuppeteerSharp.Messaging;

internal class TargetSetDiscoverTargetsRequest
{
	public class DiscoverFilter
	{
		[CompilerGenerated]
		private string <Type>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private Nullable<Boolean> <Exclude>k__BackingField; //Field offset: 0x18

		[JsonProperty(NullValueHandling = NullValueHandling::Ignore (1))]
		public Nullable<Boolean> Exclude
		{
			[CompilerGenerated]
			 set { } //Length: 5
		}

		[JsonProperty(NullValueHandling = NullValueHandling::Ignore (1))]
		public string Type
		{
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public DiscoverFilter() { }

		[CompilerGenerated]
		public void set_Exclude(Nullable<Boolean> value) { }

		[CompilerGenerated]
		public void set_Type(string value) { }

	}

	[CompilerGenerated]
	private bool <Discover>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DiscoverFilter[] <Filter>k__BackingField; //Field offset: 0x18

	public bool Discover
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DiscoverFilter[] Filter
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TargetSetDiscoverTargetsRequest() { }

	[CompilerGenerated]
	public void set_Discover(bool value) { }

	[CompilerGenerated]
	public void set_Filter(DiscoverFilter[] value) { }

}
