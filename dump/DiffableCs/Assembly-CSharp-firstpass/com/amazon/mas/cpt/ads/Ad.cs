namespace com.amazon.mas.cpt.ads;

public sealed class Ad : Jsonable
{
	private static AmazonLogger logger; //Field offset: 0x0
	[CompilerGenerated]
	private AdType <AdType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <Identifier>k__BackingField; //Field offset: 0x18

	public AdType AdType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long Identifier
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	private static Ad() { }

	public Ad() { }

	public static Ad CreateFromDictionary(Dictionary<String, Object> jsonMap) { }

	public static Ad CreateFromJson(string jsonMessage) { }

	[CompilerGenerated]
	public AdType get_AdType() { }

	[CompilerGenerated]
	public long get_Identifier() { }

	public virtual Dictionary<String, Object> GetObjectDictionary() { }

	public static List<Ad> ListFromJson(List<Object> array) { }

	public static Dictionary<String, Ad> MapFromJson(Dictionary<String, Object> jsonMap) { }

	[CompilerGenerated]
	public void set_AdType(AdType value) { }

	[CompilerGenerated]
	public void set_Identifier(long value) { }

	public string ToJson() { }

}
