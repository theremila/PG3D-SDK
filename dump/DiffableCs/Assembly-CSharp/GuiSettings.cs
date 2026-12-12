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

	internal void 丅丐丄丁上且丆丈丗(string 丞七专万丞丐一三丒, string 丒不丈七东东丑且上) { }

	internal string 丆丄下丑七丙丝丗业(string 丞七专万丞丐一三丒) { }

	internal string 万丑丗丁不丌丆丂丟(string 丞七专万丞丐一三丒) { }

	internal void 三丌丒且丑丒丏上丒(string 丞七专万丞丐一三丒, Vector3 丏上丗七丙丈下丑上) { }

	internal void 下七世与丌下丟丆世(string 丞七专万丞丐一三丒, string 丘丐且专业万丙丑丈) { }

	internal void 下万丟丙丌丈丙业丝(string 丞七专万丞丐一三丒, string 丈专丘丄丈丛东丛丞) { }

	internal string 丌丙丗三丏丈丘丁业(string 丞七专万丞丐一三丒) { }

	internal string 丌业丒下丝丗一下丅(string 丞七专万丞丐一三丒) { }

	internal void 不丌丒与丐不下丘丅(string 丞七专万丞丐一三丒, string 丄东丝世七丗丂一万) { }

	internal Color 不业专丆世丄世七七(string 丞七专万丞丐一三丒) { }

	internal string 丑万上丑下万丗专丑(string 丞七专万丞丐一三丒) { }

	internal void 丒上丂丑不三丗东丁(string 丞七专万丞丐一三丒, string 丕东丟专且丁丒丁丑) { }

	internal Vector3 丒世丁丁专丌业丄世(string 丞七专万丞丐一三丒) { }

	internal void 丗上专万与与七下丛(string 丞七专万丞丐一三丒, Vector3 上丁丄东专丅丂丏下) { }

	internal string 丗丕与丝丛丈上上丐(string 丞七专万丞丐一三丒) { }

	internal void 丗世世丌丂丟业且丕(string 丞七专万丞丐一三丒, string 丗上与丕丘丌七丕丐) { }

	internal Vector3 丕丂一丁专丂三丘丏(string 丞七专万丞丐一三丒) { }

	internal void 业下丆丈下专丟丞丑(string 丞七专万丞丐一三丒, Color 丘东专丑七丗丌业世) { }

}
