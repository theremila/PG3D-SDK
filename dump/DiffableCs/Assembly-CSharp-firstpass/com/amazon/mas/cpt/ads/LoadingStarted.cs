namespace com.amazon.mas.cpt.ads;

public sealed class LoadingStarted : Jsonable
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

	private static LoadingStarted() { }

	public LoadingStarted() { }

	public static LoadingStarted CreateFromDictionary(Dictionary<String, Object> jsonMap) { }

	public static LoadingStarted CreateFromJson(string jsonMessage) { }

	[CompilerGenerated]
	public bool get_BooleanValue() { }

	public virtual Dictionary<String, Object> GetObjectDictionary() { }

	public static List<LoadingStarted> ListFromJson(List<Object> array) { }

	public static Dictionary<String, LoadingStarted> MapFromJson(Dictionary<String, Object> jsonMap) { }

	[CompilerGenerated]
	public void set_BooleanValue(bool value) { }

	public string ToJson() { }

}
