//Type is in global namespace

[CreateAssetMenu(fileName = "EventGuiSettings", menuName = "Rilisoft/SO/Event Gui Settings")]
public class EventGuiSettings : ScriptableObject
{
	internal class ColorElement
	{
		public string name; //Field offset: 0x10
		public Color color; //Field offset: 0x18

		public ColorElement() { }

	}

	internal class ColorPalette
	{
		public List<ColorElement> colors; //Field offset: 0x10

		public ColorPalette() { }

		public Dictionary<String, Color> 丁丅丅世下丄丙丈东() { }

	}

	internal class ResouceElement
	{
		public string name; //Field offset: 0x10
		public string resouceName; //Field offset: 0x18

		public ResouceElement() { }

	}

	internal class ResoucePalette
	{
		public List<ResouceElement> resouces; //Field offset: 0x10

		public ResoucePalette() { }

		public Dictionary<String, String> 丄不与丂不丟丄丝丌() { }

	}

	internal class VectorElement
	{
		public string name; //Field offset: 0x10
		public Vector3 vector; //Field offset: 0x18

		public VectorElement() { }

	}

	internal class VectorPalette
	{
		public List<VectorElement> vectors; //Field offset: 0x10

		public VectorPalette() { }

		public Dictionary<String, Vector3> 七丌世业三丕丒不东() { }

	}

	public FogSettings fogSettings; //Field offset: 0x18
	public Color ambientCollor; //Field offset: 0x20
	public ColorPalette colorPalette; //Field offset: 0x30
	private Dictionary<String, Color> _colorDict; //Field offset: 0x38
	public ResoucePalette spritePalette; //Field offset: 0x40
	private Dictionary<String, String> _spriteDict; //Field offset: 0x48
	public ResoucePalette texturePalette; //Field offset: 0x50
	private Dictionary<String, String> _textureDict; //Field offset: 0x58
	public ResoucePalette materialPalette; //Field offset: 0x60
	private Dictionary<String, String> _materialDict; //Field offset: 0x68

	internal Dictionary<String, Color> colorDict
	{
		internal get { } //Length: 111
	}

	public Dictionary<String, String> materialDict
	{
		 get { } //Length: 111
	}

	internal Dictionary<String, String> spriteDict
	{
		internal get { } //Length: 111
	}

	public Dictionary<String, String> textureDict
	{
		 get { } //Length: 111
	}

	public EventGuiSettings() { }

	internal Dictionary<String, Color> get_colorDict() { }

	public Dictionary<String, String> get_materialDict() { }

	internal Dictionary<String, String> get_spriteDict() { }

	public Dictionary<String, String> get_textureDict() { }

	internal string 万丑丗丁不丌丆丂丟(string 丞七专万丞丐一三丒) { }

	internal void 下七世与丌下丟丆世(string 丞七专万丞丐一三丒, string 丘丐且专业万丙丑丈) { }

	internal string 丌丆丐丟丐世专专丅(string 丞七专万丞丐一三丒) { }

	internal Color 不业专丆世丄世七七(string 丞七专万丞丐一三丒) { }

	internal void 丒上丂丑不三丗东丁(string 丞七专万丞丐一三丒, string 丕东丟专且丁丒丁丑) { }

	internal string 丒东与丂丛一丕业丒(string 丞七专万丞丐一三丒) { }

	internal void 丗世世丌丂丟业且丕(string 丞七专万丞丐一三丒, string 丗上与丕丘丌七丕丐) { }

	internal void 业下丆丈下专丟丞丑(string 丞七专万丞丐一三丒, Color 丘东专丑七丗丌业世) { }

}
