//Type is in global namespace

[ExecuteInEditMode]
public class GuiApplyersGroup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丌丐世丈丌丆七丏丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public IEnumerator<丙丛七丙丛丒且丁且> load; //Field offset: 0x20
		public GuiApplyersGroup <>4__this; //Field offset: 0x28
		public int generation; //Field offset: 0x30
		public string categoryId; //Field offset: 0x38
		public string subcategoryId; //Field offset: 0x40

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
		public 丌丐世丈丌丆七丏丙(int <>1__state) { }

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

	private const string 丆丅丄东丘不丘丑丒; //Field offset: 0x0
	internal static Func<String, Boolean> 丐丏业丄丂丂七丏专; //Field offset: 0x0
	internal static Func<String, Boolean> 丆丆上丁丟不丒丒丆; //Field offset: 0x8
	[CompilerGenerated]
	private Action 丈丌丐万丞丂丌丟专; //Field offset: 0x20
	public string category; //Field offset: 0x28
	public string subcategory; //Field offset: 0x30
	public GuiSettings guiSettings; //Field offset: 0x38
	public List<GuiApplyer> allGuiApplyers; //Field offset: 0x40
	public List<GuiColorApplyer> guiColorApplyers; //Field offset: 0x48
	public List<GuiSpriteApplyer> guiSpriteApplyers; //Field offset: 0x50
	public List<GuiTextureApplyer> guiTextureApplyers; //Field offset: 0x58
	public List<GuiShaderApplyer> guiShaderApplyers; //Field offset: 0x60
	public List<GuiMaterialApplyer> guiMaterialApplyers; //Field offset: 0x68
	public List<GuiPrefabApplyer> guiPrefabApplyers; //Field offset: 0x70
	public List<GuiLocalizationApplyer> guiLocalisationApplyers; //Field offset: 0x78
	public List<GuiPositionApplyer> guiPositionApplyers; //Field offset: 0x80
	public List<GuiScaleApplyer> guiScaleApplyers; //Field offset: 0x88
	private 丏丏丂业且丏丑丄丟 丌丕上三三上万万七; //Field offset: 0x90
	private int 丝上丘丝丈丝七丝且; //Field offset: 0x98

	public event Action 丈丌丐万丞丂丌丟专
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal Nullable<丈丞丑三丄东一丑丐> 且万丒且丆丞不上业
	{
		internal get { } //Length: 92
	}

	private static GuiApplyersGroup() { }

	public GuiApplyersGroup() { }

	[CompilerGenerated]
	public void add_onSetup(Action 丞丟丙丅下万丒丙七) { }

	public override void AddApplyer(GuiApplyer 丅丄世专七丗与丈丟) { }

	[ContextMenu("Collect Applyers")]
	public override void CollectApplyers() { }

	public override Color GetColor(string 丞七专万丞丐一三丒) { }

	public override string GetLocalizationKey(string 丞七专万丞丐一三丒) { }

	public override Material GetMaterial(string 丞七专万丞丐一三丒) { }

	public override Vector3 GetPosition(string 丞七专万丞丐一三丒) { }

	public override GameObject GetPrefab(string 丞七专万丞丐一三丒, Transform 不丘丗世丛丗丈不丏) { }

	public override string GetPrefabName(string 丞七专万丞丐一三丒) { }

	public override Vector3 GetScale(string 丞七专万丞丐一三丒) { }

	public override Shader GetShader(string 丞七专万丞丐一三丒) { }

	public override string GetSprite(string 丞七专万丞丐一三丒) { }

	public override Texture GetTexture(string 丞七专万丞丐一三丒) { }

	public override void Load() { }

	public override void OnColorApplyerUpdate(GuiColorApplyer 下上东丏丂丑专上与) { }

	protected override void OnDestroy() { }

	public override void OnLocalizationApplyerUpdate(GuiLocalizationApplyer 下上东丏丂丑专上与) { }

	public override void OnMaterialApplyerUpdate(GuiMaterialApplyer 下上东丏丂丑专上与) { }

	public override void OnPositionApplyerUpdate(GuiPositionApplyer 下上东丏丂丑专上与) { }

	public override void OnPrefabApplyerUpdate(GuiPrefabApplyer 下上东丏丂丑专上与) { }

	public override void OnScaleApplyerUpdate(GuiScaleApplyer 下上东丏丂丑专上与) { }

	public override void OnShaderApplyerUpdate(GuiShaderApplyer 下上东丏丂丑专上与) { }

	public override void OnSpriteApplyerUpdate(GuiSpriteApplyer 下上东丏丂丑专上与) { }

	public override void OnTextureApplyerUpdate(GuiTextureApplyer 下上东丏丂丑专上与) { }

	[CompilerGenerated]
	public void remove_onSetup(Action 丞丟丙丅下万丒丙七) { }

	public override void Save() { }

	public override bool Setup(string 丑丅丌丛一丅不丙下, string 且丅丅不丟丅七东丂) { }

	internal Nullable<丈丞丑三丄东一丑丐> 丄丂世丑丆丙丑丌丛() { }

	private static GuiSettings 丅丛下专三万丝丟丗(string 丟丆丙丁丗上丄东丆) { }

	[IteratorStateMachine(typeof(丌丐世丈丌丆七丏丙))]
	private IEnumerator 丈丈丏丌三丏丂不丆(IEnumerator<丙丛七丙丛丒且丁且> 丈业丁丞丕世丁丏丘, string 丑丅丌丛一丅不丙下, string 且丅丅不丟丅七东丂, int 专东东丛丄丗业丈一) { }

	internal static bool 与东丙丐丌与丞万丙(string 东业东万且丌丝不一) { }

	private void 专丛丐下丂丂业与三(string 东业东万且丌丝不一, Nullable<丈丞丑三丄东一丑丐> 万丙丕下丏三丐七丘, bool 不下丆丙世丐丝丟与 = false) { }

	protected override bool 世万三丛万与丆且丛(GuiApplyer 丅丄世专七丗与丈丟) { }

	private bool 世且不丕丟万世丐三(string 丑丅丌丛一丅不丙下, string 且丅丅不丟丅七东丂) { }

	private T 丙丒丐丅丅三丏丈丘(string 东业东万且丌丝不一) { }

	internal static bool 业三丌东丌丌不丝专(string 东业东万且丌丝不一) { }

}
