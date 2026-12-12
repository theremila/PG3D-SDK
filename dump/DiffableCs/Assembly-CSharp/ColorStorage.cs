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

	public static Color 一丘丁丝丗不丅丟丙(string 丞七专万丞丐一三丒) { }

	public static bool 丂丝业丁丝丞丌上丗(string 丞七专万丞丐一三丒) { }

	public void 丅丄丁专丝丛丙三丞() { }

}
