//Type is in global namespace

[RequireComponent(typeof(UIToggle))]
public class UIControlLayoutStyleSwitcher : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static EventHandler <>9__17_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 一七丞丈丕且世东丐(object sender, EventArgs args) { }

	}

	internal class MapHolderSettings
	{
		[SerializeField]
		private 丄上丂丛东不且丙七 typeLayout; //Field offset: 0x10
		[SerializeField]
		private Texture texture; //Field offset: 0x18

		internal Texture Texture
		{
			internal get { } //Length: 5
		}

		internal 丄上丂丛东不且丙七 TypeLayout
		{
			internal get { } //Length: 4
		}

		public MapHolderSettings() { }

		internal Texture get_Texture() { }

		internal 丄上丂丛东不且丙七 get_TypeLayout() { }

	}

	[CompilerGenerated]
	private sealed class 专丌七与下丛丘丘丌
	{
		public 丄上丂丛东不且丙七 type; //Field offset: 0x10

		public 专丌七与下丛丘丘丌() { }

		internal bool 不丛丐丒丑丕丁丙丄(MapHolderSettings x) { }

	}

	[SerializeField]
	private 丗世丙丞一业丝丟丛 layoutStyle; //Field offset: 0x20
	public UIToggle topCheckbox; //Field offset: 0x28
	public SettingsToggleButtons aimingCheckbox; //Field offset: 0x30
	public SettingsToggleButtons autoShootingCheckbox; //Field offset: 0x38
	public ButtonHandler openControlsButton; //Field offset: 0x40
	public List<MapHolderSettings> MapHolderSettingsList; //Field offset: 0x48
	public UITexture mapHolder; //Field offset: 0x50
	[Header("Second fire mode")]
	public UIToggle sniperModeButton; //Field offset: 0x58
	public UIToggle onModeButton; //Field offset: 0x60
	public UIToggle offSniperModeButton; //Field offset: 0x68
	private UIToggle 丅专业丛上上丆下丞; //Field offset: 0x70
	private UIWidget 丛且丞七丈丑七东业; //Field offset: 0x78

	private bool 丈专丈且丁东丏丑丆
	{
		private get { } //Length: 29
	}

	public 上上三丟丑丏专丈丕 丗丐丙与业七三丝与
	{
		 get { } //Length: 274
	}

	public UIControlLayoutStyleSwitcher() { }

	private void Awake() { }

	public 上上三丟丑丏专丈丕 get_SelectedSecondFireMode() { }

	private void OnDestroy() { }

	private void Start() { }

	private void 丂一三丙丅上东专丕() { }

	[CompilerGenerated]
	private void 丂丒丟丘丐丝世丑丙(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丐丂丑丁且上一三丟) { }

	private void 丄东世丞丐丛世丄下() { }

	private void 丆丆丝七业丈丑丁丌(丄上丂丛东不且丙七 丐丄丈业丆七丆不丕) { }

	[CompilerGenerated]
	private void 丈一丙丝专且万且世(object 丑丝东不且丂七且丞, EventArgs 丐丂丑丁且上一三丟) { }

	[CompilerGenerated]
	private void 丈丝丏丒丅与丟丕下(object 丑丝东不且丂七且丞, EventArgs 丐丂丑丁且上一三丟) { }

	internal void 丏丆丒丘三丑丙不丑(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丏丙且丘丕丏丆专丆(object 丑丝东不且丂七且丞, EventArgs 丐丂丑丁且上一三丟) { }

	private bool 丒丛丐上丄一世丒丄() { }

	[CompilerGenerated]
	private void 丛丂七业与丈丟丛上(object 丑丝东不且丂七且丞, 丏不丒丒丕业丝业丟 丐丂丑丁且上一三丟) { }

}
