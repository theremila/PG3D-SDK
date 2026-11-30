//Type is in global namespace

[CreateAssetMenu(fileName = "ColorStorage", menuName = "ColorStorage", order = 4)]
public class ColorStorage : ScriptableObject
{
	internal class ColorEntry
	{
		public string name; //Field offset: 0x10
		public Color color; //Field offset: 0x18

		public ColorEntry() { }

	}

	internal class ColorEntryList
	{
		public string name; //Field offset: 0x10
		public List<ColorEntry> colorEntries; //Field offset: 0x18

		public ColorEntryList() { }

	}

	private static ColorStorage _instance; //Field offset: 0x0
	public List<ColorEntryList> colorLists; //Field offset: 0x18
	private Dictionary<String, Color> colorDictionary; //Field offset: 0x20

	public static ColorStorage Instance
	{
		 get { } //Length: 273
	}

	public ColorStorage() { }

	public static ColorStorage get_Instance() { }

	public static bool 一丗且丟丗且丁丌丕(string 丐下丄丆丏世丁一一) { }

	public void 三丟丆丕丅丆丆丄丑() { }

	public static Color 与与万不丏丗丘丏东(string 丐下丄丆丏世丁一一) { }

}
