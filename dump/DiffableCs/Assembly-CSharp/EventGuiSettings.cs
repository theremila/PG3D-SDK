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

		public Dictionary<String, Color> 丗不与丗三一世丞丌() { }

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

		public Dictionary<String, String> 世不万丛专丂丆七丄() { }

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

		public Dictionary<String, Vector3> 上丂且下专丁丕丈七() { }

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

	internal string 七丅丞丐丌东丘丞丅(string 丐下丄丆丏世丁一一) { }

	internal string 丄丕丑丏东丞丘东丞(string 丐下丄丆丏世丁一一) { }

	internal void 丅专丗丏丏丞东丅丌(string 丐下丄丆丏世丁一一, string 丏丄东东丈世丒业丒) { }

	internal string 上世丏七丅上下丑下(string 丐下丄丆丏世丁一一) { }

	internal void 丗丁下丌丒与专丌丘(string 丐下丄丆丏世丁一一, string 三一丕丐丞与丈丕三) { }

	internal void 丗三丙丄专丝三丒丝(string 丐下丄丆丏世丁一一, string 不丟丅上丒丄丛丐丆) { }

	internal void 业丆丗丒三丌七万丏(string 丐下丄丆丏世丁一一, Color 下三东上丆三丘丟丈) { }

	internal Color 丟与丙不丄丞丛丄与(string 丐下丄丆丏世丁一一) { }

}
