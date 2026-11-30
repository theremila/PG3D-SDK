namespace com.amazon.mas.cpt.ads;

public sealed class AdPair : Jsonable
{
	private static AmazonLogger logger; //Field offset: 0x0
	[CompilerGenerated]
	private Ad <AdOne>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Ad <AdTwo>k__BackingField; //Field offset: 0x18

	public Ad AdOne
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Ad AdTwo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private static AdPair() { }

	public AdPair() { }

	public static AdPair CreateFromDictionary(Dictionary<String, Object> jsonMap) { }

	public static AdPair CreateFromJson(string jsonMessage) { }

	[CompilerGenerated]
	public Ad get_AdOne() { }

	[CompilerGenerated]
	public Ad get_AdTwo() { }

	public virtual Dictionary<String, Object> GetObjectDictionary() { }

	public static List<AdPair> ListFromJson(List<Object> array) { }

	public static Dictionary<String, AdPair> MapFromJson(Dictionary<String, Object> jsonMap) { }

	[CompilerGenerated]
	public void set_AdOne(Ad value) { }

	[CompilerGenerated]
	public void set_AdTwo(Ad value) { }

	public string ToJson() { }

}
