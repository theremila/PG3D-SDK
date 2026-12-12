//Type is in global namespace

[CreateAssetMenu(fileName = "TextureStorage", menuName = "TextureStorage", order = 5)]
internal sealed class TextureStorage : ScriptableObject
{
	internal class TextureEntry
	{
		public string name; //Field offset: 0x10
		public Texture texture; //Field offset: 0x18

		public TextureEntry() { }

	}

	internal class TextureEntryList
	{
		public string name; //Field offset: 0x10
		public List<TextureEntry> textureEntries; //Field offset: 0x18

		public TextureEntryList() { }

	}

	private static TextureStorage _instance; //Field offset: 0x0
	public List<TextureEntryList> textureLists; //Field offset: 0x18
	private Dictionary<String, Texture> textureDictionary; //Field offset: 0x20

	internal static TextureStorage Instance
	{
		internal get { } //Length: 240
	}

	public TextureStorage() { }

	internal static TextureStorage get_Instance() { }

	internal static Texture 一丘丁丝丗不丅丟丙(string 丞七专万丞丐一三丒) { }

	internal static bool 丂丝业丁丝丞丌上丗(string 丞七专万丞丐一三丒) { }

	public void 丞丞与下与东世下下() { }

}
