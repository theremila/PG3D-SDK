namespace Rilisoft;

public class NewsHandler : ScriptableObject
{
	private static NewsHandler _instance; //Field offset: 0x0
	public List<String> ExistsIds; //Field offset: 0x18

	internal static List<String> News
	{
		internal get { } //Length: 316
	}

	public NewsHandler() { }

	internal static List<String> get_News() { }

}
