//Type is in global namespace

internal sealed class CreatePrivateGameWindow : PGBehaviour
{
	public enum 七丈丏丅丅丗丙丈丗 : int
	{
		Default = 0,
		Realistic = 1,
		Cyber = 2,
		Oldschool = 3,
	}

	[CompilerGenerated]
	private sealed class 且世下丅丆丛丙七丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CreatePrivateGameWindow <>4__this; //Field offset: 0x20
		public SceneInfo scInfo; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 且世下丅丆丛丙七丛(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public enum 丘三丏下丂丟专丛丕 : int
	{
		FPC = 0,
		TPC = 1,
	}

	public static CreatePrivateGameWindow instance; //Field offset: 0x0
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x50
	[SerializeField]
	private GameObject amounterDamageMultiplierObj; //Field offset: 0x58
	private 与丒丝三丕下丕丏与 丂专且三丆丂丅丕丌; //Field offset: 0x60
	[SerializeField]
	private GameObject amounterDamageHeadshotMultiplierObj; //Field offset: 0x68
	private 与丒丝三丕下丕丏与 丟东不不业丛丈丅丈; //Field offset: 0x70
	[SerializeField]
	private GameObject amounterGravityObj; //Field offset: 0x78
	private 与丒丝三丕下丕丏与 一丑丙丄丛丝七且下; //Field offset: 0x80
	[SerializeField]
	private GameObject amounterMovementSpeedObj; //Field offset: 0x88
	private 与丒丝三丕下丕丏与 丌丞丗与丙丁东丈丙; //Field offset: 0x90
	[SerializeField]
	private GameObject[] weaponCategoryButtonsObj; //Field offset: 0x98
	private 与丒丝三丕下丕丏与[] 丐业一丟一且丆专七; //Field offset: 0xA0
	[SerializeField]
	private GameObject toggleNoEquipmentEffectsObj; //Field offset: 0xA8
	private 与丒丝三丕下丕丏与 万丂不丕丒七七丒丆; //Field offset: 0xB0
	[SerializeField]
	private GameObject toggleNoModulesObj; //Field offset: 0xB8
	private 与丒丝三丕下丕丏与 万东丙世丏业不与丄; //Field offset: 0xC0
	[SerializeField]
	private GameObject toggleHideNicknamesObj; //Field offset: 0xC8
	private 与丒丝三丕下丕丏与 业丈丞丝丆丐丕且丁; //Field offset: 0xD0
	[SerializeField]
	private GameObject toggleNoPetsObj; //Field offset: 0xD8
	private 与丒丝三丕下丕丏与 丕万丕不专下丌业七; //Field offset: 0xE0
	[SerializeField]
	private GameObject toggleNoGadgetsObj; //Field offset: 0xE8
	private 与丒丝三丕下丕丏与 东业丈上专东丒且万; //Field offset: 0xF0
	[SerializeField]
	private GameObject toggleRealisticBallisticsObj; //Field offset: 0xF8
	private 与丒丝三丕下丕丏与 三丄丒与三丕不丂一; //Field offset: 0x100
	[SerializeField]
	private GameObject toggleHeadDamageOnlyObj; //Field offset: 0x108
	private 与丒丝三丕下丕丏与 丆东丑丝丑丏丁丘丏; //Field offset: 0x110
	[SerializeField]
	private GameObject toggleNoArmorObj; //Field offset: 0x118
	private 与丒丝三丕下丕丏与 业丌一下东丈三且与; //Field offset: 0x120
	[SerializeField]
	private GameObject switcherCameraViewObj; //Field offset: 0x128
	private 与丒丝三丕下丕丏与 丕一且丝且丂丝与与; //Field offset: 0x130
	[SerializeField]
	private GameObject switcherMovementTypeObj; //Field offset: 0x138
	private 与丒丝三丕下丕丏与 丌丄三一世丙不下丗; //Field offset: 0x140
	private bool 万下与一专三不七丙; //Field offset: 0x148
	private SceneInfo 丏且三万与丁丒与丗; //Field offset: 0x150

	public CreatePrivateGameWindow() { }

	public void CloseWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ReadMapInfo(SceneInfo 丝丂丌丆丟七七丈三) { }

	public void ReadMapInfoNextFrame(SceneInfo 丝丂丌丆丟七七丈三) { }

	public void SaveCurrentSettingsToStorager() { }

	public void SetAllDefaults() { }

	public void SetAllDefaultsButton() { }

	private void Start() { }

	public int WeaponCategoriesSelected() { }

	private bool 七丘丄世与丏丙七世() { }

	private void 丄丁不下丒丞丂且丆(List<且丕丝不丐七一一丂> 丕丏三丗丗东丝七七) { }

	private void 丈丛丕三丒不且丞丛() { }

	private void 丏丈万丗且丝东丁丅() { }

	private void 丏专丝丙一丐下世丝(bool 丈丞丗丞丞丂世丆丒) { }

	private List<且丕丝不丐七一一丂> 丕丗三丐丒专丈与不() { }

	[IteratorStateMachine(typeof(且世下丅丆丛丙七丛))]
	private IEnumerator 丙丄丄七丘丁丞三丒(SceneInfo 丝丂丌丆丟七七丈三) { }

	private void 业丂世且专丟一丈且() { }

	private void 业丘丕丆丟丕不专上(List<且丕丝不丐七一一丂> 丂丟丌丙七丛丐丒丘) { }

	private void 东丆丛不丌一丌丈丑(List<CategoryNames> 丒东丁且丆业一丂丂) { }

}
