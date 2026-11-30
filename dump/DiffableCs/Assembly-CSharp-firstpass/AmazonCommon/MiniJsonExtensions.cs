namespace AmazonCommon;

[Extension]
public static class MiniJsonExtensions
{

	[Extension]
	public static ArrayList arrayListFromJson(string json) { }

	[Extension]
	public static Hashtable hashtableFromJson(string json) { }

	[Extension]
	public static string toJson(Hashtable obj) { }

	[Extension]
	public static string toJson(Dictionary<String, String> obj) { }

	[Extension]
	public static string toJson(Dictionary<String, Double> obj) { }

}
