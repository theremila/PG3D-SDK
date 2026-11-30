namespace com.amazon.mas.cpt.ads;

public sealed class IsReady : Jsonable
{
	private static AmazonLogger logger; //Field offset: 0x0
	[CompilerGenerated]
	private bool <BooleanValue>k__BackingField; //Field offset: 0x10

	public bool BooleanValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private static IsReady() { }

	public IsReady() { }

	public static IsReady CreateFromDictionary(Dictionary<String, Object> jsonMap) { }

	public static IsReady CreateFromJson(string jsonMessage) { }

	[CompilerGenerated]
	public bool get_BooleanValue() { }

	public virtual Dictionary<String, Object> GetObjectDictionary() { }

	public static List<IsReady> ListFromJson(List<Object> array) { }

	public static Dictionary<String, IsReady> MapFromJson(Dictionary<String, Object> jsonMap) { }

	[CompilerGenerated]
	public void set_BooleanValue(bool value) { }

	public string ToJson() { }

}
