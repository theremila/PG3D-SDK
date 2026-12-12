//Type is in global namespace

public class SkinEditorController : MonoBehaviour
{
	internal enum 丛与东七丘丒丆与丐 : int
	{
		SkinPers = 0,
		Cape = 1,
		LogoClan = 2,
	}

	internal enum 东丌不专丅东七三丟 : int
	{
		Pencil = 0,
		Brash = 1,
		Eraser = 2,
		Fill = 3,
		Pipette = 4,
	}

	[CompilerGenerated]
	private static Action<String> 丂且三与丄且丕业东; //Field offset: 0x0
	internal static Color 丒专丏东丄三丟丐且; //Field offset: 0x8
	internal static Color[] 与世丘丙丏且一丘万; //Field offset: 0x18
	internal static 东丌不专丅东七三丟 丑与丂世丆丁丏专上; //Field offset: 0x20
	internal static 东丌不专丅东七三丟 东且丏丏下丁丂与三; //Field offset: 0x24
	internal static 丛与东七丘丒丆与丐 丄丅丗丒业丗东三丂; //Field offset: 0x28
	internal static SkinEditorController 丘下一丐丕丑与东丝; //Field offset: 0x30
	internal static Texture2D 专丘丟丅丆丕丟一丏; //Field offset: 0x38
	internal static string 丆丟万东丕专三丑下; //Field offset: 0x40
	internal static Dictionary<String, Dictionary`2<String, Rect>> 万东上一丙万且丕丐; //Field offset: 0x48
	internal static Dictionary<String, Dictionary`2<String, Texture2D>> 业上丏丕丂丘丈丌与; //Field offset: 0x50
	internal static bool 丛专与下丞丝世一且; //Field offset: 0x58
	internal static bool 与丁世丏一东丑丙业; //Field offset: 0x59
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
	private List<GameObject> 丄丑与丌上世东丅丒; //Field offset: 0x1D8
	private string 世丄丅下丁不丈东丆; //Field offset: 0x1E0
	public UISprite[] colorOnBrashSprites; //Field offset: 0x1E8
	public FrameResizer frameResizer; //Field offset: 0x1F0
	public UIWrapContent skinPresentsWrap; //Field offset: 0x1F8
	private List<String> 世丘丌且丂三丒七丝; //Field offset: 0x200
	private CharacterInterfaceV2 丙丘丈丂丈丈丄世丄; //Field offset: 0x208
	private bool 丗丄丏业丝万丘丗与; //Field offset: 0x210
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x218

	internal static event Action<String> 丂且三与丄且丕业东
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	private List<String> 丏丟丅丕上丝丅丂丌
	{
		private get { } //Length: 110
		private set { } //Length: 19
	}

	private static SkinEditorController() { }

	public SkinEditorController() { }

	private void Awake() { }

	public void HandleSetColorClicked(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	public void HandleSetHistoryColorClicked(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SelectPart(string 丈且丘丄丘不丐丈丘) { }

	public void SetColorClickedUp() { }

	private void Start() { }

	public void UpdateTexturesPartsInDictionary() { }

	private void 丁且丙业丕与丄丝丑() { }

	private void 丂七丂丈丈下丛丒七(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 七七丌不专丛且丝专(Color 丘东专丑七丗丌业世) { }

	internal void 七丌丄丂丝丒丈丐丛() { }

	private void 丅专专丆世且三丒丗(Color 丘东专丑七丗丌业世) { }

	private void 丅丘与丘丙三业不丅(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private List<String> 丅丘丑且丞三丐丆丛() { }

	private void 万丙丐丁上上丗丟丆(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	private void 丈丙七丗丑丕丑丅丞() { }

	private void 三下丗丈世丒丑丝丂() { }

	private void 三与丈且丗丅丁丏丏(GameObject 丕世上丌丆丌丑丆且, int 丌丂丟丁不丕万丆丙, int 与丞丙丟丁丄且丄丕) { }

	private void 上与丝丄丘与丐世专() { }

	private void 上丛丌不世丟丈且丅(string 丈且丘丄丘不丐丈丘) { }

	private void 下上丑丅丁丛且丛丟(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 不丘一与丕丝丗与七(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	internal static Texture2D 不丟丁丄万丗丘丌下(Dictionary<String, Dictionary`2<String, Texture2D>> 世世丙丘三东丁三丈) { }

	private void 与丑下一且不丟业业() { }

	private void 丏丌丗不丑丆业与且(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丏专七丝丑七丝丁丈(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丑一七丑丘丆丈三丛(GameObject 丕世上丌丆丌丑丆且) { }

	private void 丑一七丑丘丆丈三丛(int 东三丑丗丟丟丑丘与) { }

	private void 丑丟三万世丌丞丐上(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	internal static void 丒丑丈丕与丘丏丈丝(Action<String> 丞丟丙丅下万丒丙七) { }

	private void 专丟丙丞三丛丂丂丌(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 且丄丈一丂下丞丐丙() { }

	private void 世丗丕丝丗与丈且不(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丘丙丅丅不丙丌丂世(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丘丝丆三丁上丝丝丞(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 业丈上三丄业一与丂(List<String> 丞丟丙丅下万丒丙七) { }

	private Texture2D 业专上丌与丁一七一(Texture2D 丝丈一丘丝丟专丁丟, Rect 丅丕世与丅丛丁下丆) { }

	private void 丛丌丆下丙丐三丘丙(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丛丌丐且丟丈丝上丈() { }

	[CompilerGenerated]
	internal static void 东丂丒东上七且业丘(Action<String> 丞丟丙丅下万丒丙七) { }

	private void 东丌丝上丌三万下下(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 东丕丝丗丑东丆丁丟(EventArgs 丝一丒丙丕丄一丙丙 = null) { }

	private void 东世丕一丅一丗七与(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丝三东丄丟不丄丐丑(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	internal void 丟丅业业丌不丞且丂() { }

	[CompilerGenerated]
	private void 丟专丘上丅丛上丅丆() { }

}
