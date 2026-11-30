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

		internal void 丂丁丑世下与丌丌丞(object sender, EventArgs args) { }

	}

	internal class MapHolderSettings
	{
		[SerializeField]
		private 下丌丟上丟业丗丅东 typeLayout; //Field offset: 0x10
		[SerializeField]
		private Texture texture; //Field offset: 0x18

		internal Texture Texture
		{
			internal get { } //Length: 5
		}

		internal 下丌丟上丟业丗丅东 TypeLayout
		{
			internal get { } //Length: 4
		}

		public MapHolderSettings() { }

		internal Texture get_Texture() { }

		internal 下丌丟上丟业丗丅东 get_TypeLayout() { }

	}

	[CompilerGenerated]
	private sealed class 丏丙一丄下业丈东丘
	{
		public 下丌丟上丟业丗丅东 type; //Field offset: 0x10

		public 丏丙一丄下业丈东丘() { }

		internal bool 丑且丏丘丐丞与上丝(MapHolderSettings x) { }

	}

	[SerializeField]
	private 东世丌世下万丆丛丗 layoutStyle; //Field offset: 0x20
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
	private UIToggle 丐世三东丕丄七丂丟; //Field offset: 0x70
	private UIWidget 且不丂万丕一丌丐丕; //Field offset: 0x78

	public 与丗丑丒且丑丏上丞 上一丂与丄丛丞丁不
	{
		 get { } //Length: 274
	}

	private bool 且七丗万上下丙丂专
	{
		private get { } //Length: 29
	}

	public UIControlLayoutStyleSwitcher() { }

	private void Awake() { }

	public 与丗丑丒且丑丏上丞 get_SelectedSecondFireMode() { }

	private void OnDestroy() { }

	private void Start() { }

	[CompilerGenerated]
	private void 一丄丂一丈丗三丝丛(object 丂且一丙丅丄丆丕下, EventArgs 丌丗与丈丂下丂丛七) { }

	private void 七下一丄丞丛一且万() { }

	[CompilerGenerated]
	private void 丅丄上东三专丏三丒(object 丂且一丙丅丄丆丕下, EventArgs 丌丗与丈丂下丂丛七) { }

	[CompilerGenerated]
	private void 丈七业丗与且上东丝(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 丌丗与丈丂下丂丛七) { }

	private bool 上丟丈丁三丝丕丁丄() { }

	internal void 丑丁七丙丙上丏丒丐(bool 丞丟丟上七丗不下丐) { }

	private void 且世丈丟丑丈丙丕与() { }

	private void 丘七丈丏丕丘丏上专(下丌丟上丟业丗丅东 专万丁丌且丌万丟丘) { }

	[CompilerGenerated]
	private void 东丝丄丏东万与丐丒(object 丂且一丙丅丄丆丕下, 丏一下丙三专东上上 丌丗与丈丂下丂丛七) { }

	[CompilerGenerated]
	private void 丞专上丈一丑丘丁丁(object 丂且一丙丅丄丆丕下, EventArgs 丌丗与丈丂下丂丛七) { }

}
