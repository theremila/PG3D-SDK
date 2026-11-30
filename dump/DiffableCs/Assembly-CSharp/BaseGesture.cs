//Type is in global namespace

internal class BaseGesture : PGBehaviour
{
	[CompilerGenerated]
	private Action 专丅丑丐专且万丞丗; //Field offset: 0x50
	[CompilerGenerated]
	private Action 丏丝丈丟丁丆专丂专; //Field offset: 0x58
	public UIRect uiRect; //Field offset: 0x60
	protected List<Int32> 与丗丆丝不丐丈丑不; //Field offset: 0x68
	protected bool 万丒一一一不丏丅丆; //Field offset: 0x70
	private bool 丝丟丂且不丌丟不丝; //Field offset: 0x71

	public event Action 丏丝丈丟丁丆专丂专
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 专丅丑丐专且万丞丗
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override bool 丟七七一丌三一丒丟
	{
		 get { } //Length: 5
	}

	public BaseGesture() { }

	[CompilerGenerated]
	public void add_onEnd(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_onStart(Action 丞丟丟上七丗不下丐) { }

	public override void CancelGesture() { }

	public override bool get_Occurring() { }

	public Nullable<Touch> GetTouch(int 丏丛七专三丕丆世一) { }

	protected override void LateUpdate() { }

	protected override void OnApplicationFocus(bool 且丟丂丂专丗丆丄丕) { }

	protected override void OnApplicationPause(bool 丈丆丄丛上且丌丁丞) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	[CompilerGenerated]
	public void remove_onEnd(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_onStart(Action 丞丟丟上七丗不下丐) { }

	protected override void 丅下三丈丙丒七丙丛(Touch 丄世丗东万丆丑不七) { }

	protected override void 不丞七专丏丒丟丂三(Touch 丄世丗东万丆丑不七) { }

	private void 丐丂丈丞丞丑丝丈业(Touch 丄世丗东万丆丑不七) { }

	private void 丑丑世丛业与丞丛丆(Touch 丄世丗东万丆丑不七) { }

	protected override void 丘上丘丅丞业且三东() { }

	protected override void 业万与丝丛丗下丐万() { }

	protected override void 丛丂上丗丂丁世丒下() { }

}
