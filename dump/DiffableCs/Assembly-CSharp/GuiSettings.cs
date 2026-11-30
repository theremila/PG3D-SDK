//Type is in global namespace

[CreateAssetMenu(fileName = "GuiSettings", menuName = "Rilisoft/SO/Gui Settings")]
public class GuiSettings : ScriptableObject
{
	public ColorPalette colorPalette; //Field offset: 0x18
	private Dictionary<String, Color> _colorDict; //Field offset: 0x20
	public ResoucePalette spritePalette; //Field offset: 0x28
	private Dictionary<String, String> _spriteDict; //Field offset: 0x30
	public ResoucePalette texturePalette; //Field offset: 0x38
	private Dictionary<String, String> _textureDict; //Field offset: 0x40
	public ResoucePalette shaderPalette; //Field offset: 0x48
	private Dictionary<String, String> _shaderDict; //Field offset: 0x50
	public ResoucePalette materialPalette; //Field offset: 0x58
	private Dictionary<String, String> _materialDict; //Field offset: 0x60
	public ResoucePalette prefabPalette; //Field offset: 0x68
	private Dictionary<String, String> _prefabDict; //Field offset: 0x70
	public ResoucePalette localizationKeyPalette; //Field offset: 0x78
	private Dictionary<String, String> _localizationKeyDict; //Field offset: 0x80
	public VectorPalette positionPalette; //Field offset: 0x88
	private Dictionary<String, Vector3> _positionDict; //Field offset: 0x90
	public VectorPalette scalePalette; //Field offset: 0x98
	private Dictionary<String, Vector3> _scaleDict; //Field offset: 0xA0

	internal Dictionary<String, Color> colorDict
	{
		internal get { } //Length: 111
	}

	internal Dictionary<String, String> localizationKeyDict
	{
		internal get { } //Length: 126
	}

	internal Dictionary<String, String> materialDict
	{
		internal get { } //Length: 111
	}

	internal Dictionary<String, Vector3> positionDict
	{
		internal get { } //Length: 129
	}

	internal Dictionary<String, String> prefabDict
	{
		internal get { } //Length: 111
	}

	internal Dictionary<String, Vector3> scaleDict
	{
		internal get { } //Length: 129
	}

	internal Dictionary<String, String> shaderDict
	{
		internal get { } //Length: 111
	}

	internal Dictionary<String, String> spriteDict
	{
		internal get { } //Length: 111
	}

	internal Dictionary<String, String> textureDict
	{
		internal get { } //Length: 111
	}

	public GuiSettings() { }

	internal Dictionary<String, Color> get_colorDict() { }

	internal Dictionary<String, String> get_localizationKeyDict() { }

	internal Dictionary<String, String> get_materialDict() { }

	internal Dictionary<String, Vector3> get_positionDict() { }

	internal Dictionary<String, String> get_prefabDict() { }

	internal Dictionary<String, Vector3> get_scaleDict() { }

	internal Dictionary<String, String> get_shaderDict() { }

	internal Dictionary<String, String> get_spriteDict() { }

	internal Dictionary<String, String> get_textureDict() { }

	internal void 一丞丒不丂下丟下丕(string 丐下丄丆丏世丁一一, string 丟丅上丕丟丌世丛丐) { }

	internal Vector3 七上下丘专业丞丁丑(string 丐下丄丆丏世丁一一) { }

	internal Vector3 丅丂万丁业业上丟丗(string 丐下丄丆丏世丁一一) { }

	internal void 丅专丗丏丏丞东丅丌(string 丐下丄丆丏世丁一一, string 丏丄东东丈世丒业丒) { }

	internal string 三一丐丟丑上业丄丑(string 丐下丄丆丏世丁一一) { }

	internal string 上一三丈三丙与一专(string 丐下丄丆丏世丁一一) { }

	internal string 上世丏七丅上下丑下(string 丐下丄丆丏世丁一一) { }

	internal void 丗丁下丌丒与专丌丘(string 丐下丄丆丏世丁一一, string 三一丕丐丞与丈丕三) { }

	internal void 丗三丙丄专丝三丒丝(string 丐下丄丆丏世丁一一, string 不丟丅上丒丄丛丐丆) { }

	internal void 丕丑丞丅丅丞业丐丅(string 丐下丄丆丏世丁一一, Vector3 丂不丆丏丏一专丁丏) { }

	internal void 丘丒丑专万不与丞世(string 丐下丄丆丏世丁一一, string 丑一丙丗丐丅不一丑) { }

	internal void 丙专丌丌与丈专丘丏(string 丐下丄丆丏世丁一一, Vector3 三三丟丝丕丝上丕专) { }

	internal string 业丅万东业丂世不上(string 丐下丄丆丏世丁一一) { }

	internal void 业丆丗丒三丌七万丏(string 丐下丄丆丏世丁一一, Color 下三东上丆三丘丟丈) { }

	internal void 丛专且与世丄丐丘丐(string 丐下丄丆丏世丁一一, string 丘七七七丙与一一丂) { }

	internal string 丞丏下丗七七东丞丛(string 丐下丄丆丏世丁一一) { }

	internal Color 丟与丙不丄丞丛丄与(string 丐下丄丆丏世丁一一) { }

	internal string 丟专丂专世丅世丗不(string 丐下丄丆丏世丁一一) { }

}
