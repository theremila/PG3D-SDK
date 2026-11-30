//Type is in global namespace

[ExecuteInEditMode]
public class GuiApplyersGroup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 世丆下丑丒丄业丟丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public IEnumerator<专丒丂丝业丅丐丝丟> load; //Field offset: 0x20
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
		public 世丆下丑丒丄业丟丛(int <>1__state) { }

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

	internal static Func<String, Boolean> 万丒丐下上业丄专与; //Field offset: 0x0
	private const string 丂丌下万丟丅与上丏; //Field offset: 0x0
	[CompilerGenerated]
	private Action 丕丂万丆丕丂专下下; //Field offset: 0x20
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
	private 万专丈业丐丄上丌丛 丅不一丛专下丐丆万; //Field offset: 0x90
	private int 丕万上丞丟丁丘丞专; //Field offset: 0x98

	public event Action 丕丂万丆丕丂专下下
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal Nullable<且世丄三丈世上不一> 丛三丐丘丝丆丕丌不
	{
		internal get { } //Length: 92
	}

	private static GuiApplyersGroup() { }

	public GuiApplyersGroup() { }

	[CompilerGenerated]
	public void add_onSetup(Action 丞丟丟上七丗不下丐) { }

	public override void AddApplyer(GuiApplyer 丆丑东不丕一与丕丁) { }

	[ContextMenu("Collect Applyers")]
	public override void CollectApplyers() { }

	public override Color GetColor(string 丐下丄丆丏世丁一一) { }

	public override string GetLocalizationKey(string 丐下丄丆丏世丁一一) { }

	public override Material GetMaterial(string 丐下丄丆丏世丁一一) { }

	public override Vector3 GetPosition(string 丐下丄丆丏世丁一一) { }

	public override GameObject GetPrefab(string 丐下丄丆丏世丁一一, Transform 三业丆丁丞下丒丌万) { }

	public override string GetPrefabName(string 丐下丄丆丏世丁一一) { }

	public override Vector3 GetScale(string 丐下丄丆丏世丁一一) { }

	public override Shader GetShader(string 丐下丄丆丏世丁一一) { }

	public override string GetSprite(string 丐下丄丆丏世丁一一) { }

	public override Texture GetTexture(string 丐下丄丆丏世丁一一) { }

	public override void Load() { }

	public override void OnColorApplyerUpdate(GuiColorApplyer 丒三丕丞东丑上且丙) { }

	protected override void OnDestroy() { }

	public override void OnLocalizationApplyerUpdate(GuiLocalizationApplyer 丒三丕丞东丑上且丙) { }

	public override void OnMaterialApplyerUpdate(GuiMaterialApplyer 丒三丕丞东丑上且丙) { }

	public override void OnPositionApplyerUpdate(GuiPositionApplyer 丒三丕丞东丑上且丙) { }

	public override void OnPrefabApplyerUpdate(GuiPrefabApplyer 丒三丕丞东丑上且丙) { }

	public override void OnScaleApplyerUpdate(GuiScaleApplyer 丒三丕丞东丑上且丙) { }

	public override void OnShaderApplyerUpdate(GuiShaderApplyer 丒三丕丞东丑上且丙) { }

	public override void OnSpriteApplyerUpdate(GuiSpriteApplyer 丒三丕丞东丑上且丙) { }

	public override void OnTextureApplyerUpdate(GuiTextureApplyer 丒三丕丞东丑上且丙) { }

	[CompilerGenerated]
	public void remove_onSetup(Action 丞丟丟上七丗不下丐) { }

	public override void Save() { }

	public override bool Setup(string 丗丐丅万专业丑丁与, string 不丄丟丅丄丆丑丏丝) { }

	private bool 丄丝丏下丕丅丁丝丝(string 丗丐丅万专业丑丁与, string 不丄丟丅丄丆丑丏丝) { }

	[IteratorStateMachine(typeof(世丆下丑丒丄业丟丛))]
	private IEnumerator 丆丐丂丅丑东丈丘丈(IEnumerator<专丒丂丝业丅丐丝丟> 丈丕七丛丅丈丏丁丘, string 丗丐丅万专业丑丁与, string 不丄丟丅丄丆丑丏丝, int 下丛一且与丆丒丏丂) { }

	internal static bool 万丕三三丟下下上丕(string 业丁上丏丕一丒丅丟) { }

	private static GuiSettings 丈七上下丈丄丕东东(string 丄上业丆丑七且丞不) { }

	private void 与业丞世丛七万丁丂(string 业丁上丏丕一丒丅丟, Nullable<且世丄三丈世上不一> 丛上上丕万丐三丘且, bool 丂专丂三世七丟且丒 = false) { }

	protected override bool 丒丆丞东丂下丛丑丌(GuiApplyer 丆丑东不丕一与丕丁) { }

	private T 丝上一世丄下业丛丘(string 业丁上丏丕一丒丅丟) { }

	internal Nullable<且世丄三丈世上不一> 丟丄一丕一丂丘一丕() { }

}
