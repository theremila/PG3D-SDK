//Type is in global namespace

public class DialogWindowController : MonoBehaviour
{
	public static bool StateEnable; //Field offset: 0x0
	private IDisposable 丗业且东东丆丒七丅; //Field offset: 0x20
	private bool 不丁三且丑七业丄丕; //Field offset: 0x28
	[SerializeField]
	protected GameObject backCollider; //Field offset: 0x30
	[SerializeField]
	protected UIButton cancelButton; //Field offset: 0x38
	[SerializeField]
	private GameObject loadingCircle; //Field offset: 0x40
	[SerializeField]
	protected UILabel messageLabel; //Field offset: 0x48
	[SerializeField]
	protected UIButton okButton; //Field offset: 0x50
	[CompilerGenerated]
	private Action 丂一且专丞东三三丁; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丅丞丅东丑一世且丑; //Field offset: 0x60

	public event Action 丂一且专丞东三三丁
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丅丞丅东丑一世且丑
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	protected bool 专丅世丆丅三丄与丞
	{
		 get { } //Length: 5
		 set { } //Length: 152
	}

	public DialogWindowController() { }

	[CompilerGenerated]
	public void add_OnCancelAction(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_OnOkAction(Action 丞丟丙丅下万丒丙七) { }

	private void Awake() { }

	public void CloseWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnCancelAction(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_OnOkAction(Action 丞丟丙丅下万丒丙七) { }

	public override void TryShowDialog(string 丟东东丟丗丛丝世丐 = null) { }

	protected override void 一丌丆丟一丗世丒与() { }

	protected void 丈丝丏丙丑专丈丗万() { }

	protected void 下丟万丞不丘不且专() { }

	protected override void 不丞丆丛东丟与丑丝(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	protected bool 丑与丑丕下业丒丕丌() { }

	protected void 丘丆丄丂与不丕丌下(bool 丞丟丙丅下万丒丙七) { }

	protected override void 丙丑丄丞下丒三丘业(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	protected override void 丞丏专世丆上世丐丏(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

}
