//Type is in global namespace

[Extension]
internal static class MiniJsonExtensions
{

	[Extension]
	internal static ArrayList arrayListFromJson(string json) { }

	[Extension]
	internal static Hashtable hashtableFromJson(string json) { }

	[Extension]
	internal static string toJson(Hashtable obj) { }

	[Extension]
	internal static string toJson(Dictionary<String, String> obj) { }

}
