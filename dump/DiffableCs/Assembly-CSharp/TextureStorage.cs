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

	internal static bool 一丗且丟丗且丁丌丕(string 丐下丄丆丏世丁一一) { }

	internal static Texture 与与万不丏丗丘丏东(string 丐下丄丆丏世丁一一) { }

	public void 丑上丈丟专丏丑且且() { }

}
