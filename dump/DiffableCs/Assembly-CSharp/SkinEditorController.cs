//Type is in global namespace

public class SkinEditorController : MonoBehaviour
{
	internal enum 且丄业一不丐且丐东 : int
	{
		SkinPers = 0,
		Cape = 1,
		LogoClan = 2,
	}

	internal enum 丟丌与东丙一丅一丑 : int
	{
		Pencil = 0,
		Brash = 1,
		Eraser = 2,
		Fill = 3,
		Pipette = 4,
	}

	[CompilerGenerated]
	private static Action<String> 丐丌丘专丟丅丂丘丐; //Field offset: 0x0
	internal static Color 丐丕专与世世丙下丗; //Field offset: 0x8
	internal static Color[] 丑丄上丐三丌下丈丅; //Field offset: 0x18
	internal static 丟丌与东丙一丅一丑 丂下世丈七三丈丞丟; //Field offset: 0x20
	internal static 丟丌与东丙一丅一丑 丛一丏专丁三下丛丌; //Field offset: 0x24
	internal static 且丄业一不丐且丐东 不丏丅世万世丌丂七; //Field offset: 0x28
	internal static SkinEditorController 业丅业万世丐万三上; //Field offset: 0x30
	internal static Texture2D 丒世业丟世丛丐丗丟; //Field offset: 0x38
	internal static string 丑丑丐与丌丈业专专; //Field offset: 0x40
	internal static Dictionary<String, Dictionary`2<String, Rect>> 与万丂丛丂丏丄世丒; //Field offset: 0x48
	internal static Dictionary<String, Dictionary`2<String, Texture2D>> 丁丒丈丟丁丘丟一世; //Field offset: 0x50
	internal static bool 丙业丁上一丑丕丟万; //Field offset: 0x58
	internal static bool 丗丈丒东丝丅七丞丏; //Field offset: 0x59
	public GameObject topPart; //Field offset: 0x20
	public GameObject downPart; //Field offset: 0x28
	public GameObject leftPart; //Field offset: 0x30
	public GameObject frontPart; //Field offset: 0x38
	public GameObject rigthPart; //Field offset: 0x40
	public GameObject backPart; //Field offset: 0x48
	public ButtonHandler saveButton; //Field offset: 0x50
	public ButtonHandler backButton; //Field offset: 0x58
	public ButtonHandler fillButton; //Field offset: 0x60
	public ButtonHandler eraserButton; //Field offset: 0x68
	public ButtonHandler brashButton; //Field offset: 0x70
	public ButtonHandler pencilButton; //Field offset: 0x78
	public ButtonHandler pipetteButton; //Field offset: 0x80
	public ButtonHandler colorButton; //Field offset: 0x88
	public ButtonHandler okColorInPalitraButton; //Field offset: 0x90
	public ButtonHandler setColorButton; //Field offset: 0x98
	public ButtonHandler saveChangesButton; //Field offset: 0xA0
	public ButtonHandler cancelInSaveChangesButton; //Field offset: 0xA8
	public ButtonHandler okInSaveSkin; //Field offset: 0xB0
	public ButtonHandler cancelInSaveSkin; //Field offset: 0xB8
	public ButtonHandler yesInLeaveSave; //Field offset: 0xC0
	public ButtonHandler noInLeaveSave; //Field offset: 0xC8
	public ButtonHandler prevHistoryButton; //Field offset: 0xD0
	public ButtonHandler nextHistoryButton; //Field offset: 0xD8
	public ButtonHandler yesSaveButtonInEdit; //Field offset: 0xE0
	public ButtonHandler noSaveButtonInEdit; //Field offset: 0xE8
	public ButtonHandler presetsButton; //Field offset: 0xF0
	public ButtonHandler closePresetPanelButton; //Field offset: 0xF8
	public ButtonHandler selectPresetButton; //Field offset: 0x100
	public ButtonHandler centeredPresetButton; //Field offset: 0x108
	public GameObject previewPers; //Field offset: 0x110
	public GameObject previewPersShadow; //Field offset: 0x118
	public GameObject skinPreviewPanel; //Field offset: 0x120
	public GameObject partPreviewPanel; //Field offset: 0x128
	public GameObject editorPanel; //Field offset: 0x130
	public GameObject colorPanel; //Field offset: 0x138
	public GameObject saveChangesPanel; //Field offset: 0x140
	public GameObject saveSkinPanel; //Field offset: 0x148
	public GameObject leavePanel; //Field offset: 0x150
	public GameObject savePanelInEditorTexture; //Field offset: 0x158
	public GameObject presetsPanel; //Field offset: 0x160
	public string selectedPartName; //Field offset: 0x168
	public GameObject selectedSide; //Field offset: 0x170
	public UILabel pensilLabel; //Field offset: 0x178
	public UILabel brashLabel; //Field offset: 0x180
	public UILabel eraserLabel; //Field offset: 0x188
	public UILabel fillLabel; //Field offset: 0x190
	public UILabel pipetteLabel; //Field offset: 0x198
	public UITexture editorTexture; //Field offset: 0x1A0
	public UISprite oldColor; //Field offset: 0x1A8
	public UISprite newColor; //Field offset: 0x1B0
	public UISprite[] colorHistorySprites; //Field offset: 0x1B8
	public ButtonHandler[] colorHistoryButtons; //Field offset: 0x1C0
	public UIInput skinNameInput; //Field offset: 0x1C8
	public bool isSaveAndExit; //Field offset: 0x1D0
	private List<GameObject> 丂丅丑丈与丙一丐丝; //Field offset: 0x1D8
	private string 上三不万丈丑与与丑; //Field offset: 0x1E0
	public UISprite[] colorOnBrashSprites; //Field offset: 0x1E8
	public FrameResizer frameResizer; //Field offset: 0x1F0
	public UIWrapContent skinPresentsWrap; //Field offset: 0x1F8
	private List<String> 三上丄丒丟与丈下丁; //Field offset: 0x200
	private CharacterInterfaceV2 与业专世七丝七上丗; //Field offset: 0x208
	private bool 且丐丅丐东丂丅丏丙; //Field offset: 0x210
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x218

	internal static event Action<String> 丐丌丘专丟丅丂丘丐
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	private List<String> 丅丅丌丑丑丙丛丑丌
	{
		private get { } //Length: 110
		private set { } //Length: 19
	}

	private static SkinEditorController() { }

	public SkinEditorController() { }

	private void Awake() { }

	public void HandleSetColorClicked(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public void HandleSetHistoryColorClicked(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SelectPart(string 东与丗丅丂丑七丙且) { }

	public void SetColorClickedUp() { }

	private void Start() { }

	public void UpdateTexturesPartsInDictionary() { }

	private void 一一上丌丅丞丂与丝() { }

	private List<String> 一丂东丌丐东世不世() { }

	private void 丁丂丏丟丏且丄三不(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丂东专丗丅丂丂丄丘(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private Texture2D 七三世丞丟丄世一与(Texture2D 丈丑丘万丅下丞丆不, Rect 万丄丗丆丐一丗下丙) { }

	[CompilerGenerated]
	internal static void 丄丕与万丆丙三丗专(Action<String> 丞丟丟上七丗不下丐) { }

	private void 丅与丟丑丁三万丝丝() { }

	private void 丆丅七一东上丒丕丈(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丆丟丆且丙一丙一不(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 万丂东丟业万丟丑且(string 东与丗丅丂丑七丙且) { }

	private void 三上丕丁三业七丝丁(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丌不世且丘七丁丂丘(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丌丕一丁丛丂丆丟丑(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丏丘丄丛与丆与不丏(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丐丗下丘丅丏下且万(GameObject 且丄丐丄丒丌东丙万, int 三下丂丐丟丝丅一丙, int 丅丕万丈且丂下专世) { }

	private void 丐业东业专一丁上七(int 丏丛七专三丕丆世一) { }

	private void 丐业东业专一丁上七(GameObject 且丄丐丄丒丌东丙万) { }

	internal void 丒丅丝丆丏业丑丈丈() { }

	private void 丒丏丄丞丁一与下丙(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 专丌且丏丛专上三丙() { }

	private void 专丐丈丈七丂丐且丟(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 专丞丈丟丆上丗丈一() { }

	private void 丗丑丗东三与丂万丒(Color 下三东上丆三丘丟丈) { }

	internal void 丗专不丄且丒不丆丙() { }

	private void 丕丁丌丅上一丟丌上(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丕万专与丘丏丐丒丑(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	private void 世万丏不丅万业丒丄() { }

	[CompilerGenerated]
	internal static void 世丑三丂丕不丂七七(Action<String> 丞丟丟上七丗不下丐) { }

	private void 丘世丒丐丙丘丐丑丐(EventArgs 三丆专丒丆丙丗丕上 = null) { }

	private void 丘世丟一丙上且丑丈(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 业丛丂丛丝丑丒丙一() { }

	private void 东丆丛丏丝丘下下丏() { }

	[CompilerGenerated]
	private void 东三与丆丐丂丏丑丞() { }

	private void 东上丗与业七世丕世(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	internal static Texture2D 东专七丆丑丌不丕丄(Dictionary<String, Dictionary`2<String, Texture2D>> 与丅丈丗上丆专且且) { }

	private void 东且丕专丑丅丄下丝(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丝丌丏丞世丂丈不下(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丝丑丝丞三下专丘丑(Color 下三东上丆三丘丟丈) { }

	private void 丝丒丑不下丞丕丂丈(List<String> 丞丟丟上七丗不下丐) { }

}
