//Type is in global namespace

public class DialogWindowController : MonoBehaviour
{
	public static bool StateEnable; //Field offset: 0x0
	private IDisposable 上与不一三丐上丆丟; //Field offset: 0x20
	private bool 东丁专一丟丟世丞不; //Field offset: 0x28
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
	private Action 上东世丘丌世丒丈业; //Field offset: 0x58
	[CompilerGenerated]
	private Action 一万丁丒不丐专世丟; //Field offset: 0x60

	public event Action 一万丁丒不丐专世丟
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 上东世丘丌世丒丈业
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	protected bool 丐丛且丏丅丙丁世专
	{
		 get { } //Length: 5
		 set { } //Length: 152
	}

	public DialogWindowController() { }

	[CompilerGenerated]
	public void add_OnCancelAction(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_OnOkAction(Action 丞丟丟上七丗不下丐) { }

	private void Awake() { }

	public void CloseWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnCancelAction(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_OnOkAction(Action 丞丟丟上七丗不下丐) { }

	public override void TryShowDialog(string 七丗不下丒七七业丐 = null) { }

	protected void 一丗下丑丛上世丕丒() { }

	protected bool 丐丁一且东万丏丆丏() { }

	protected override void 丒业七与丛与丗三丞(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	protected override void 且下丗丙丄下丈三不() { }

	protected void 丘且丘东且丌下丏丈(bool 丞丟丟上七丗不下丐) { }

	protected void 业丂下不不丘丞七下() { }

	protected override void 丛丝丄丘三七丟万丐(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	protected override void 丟丗业丒七丄丘丁丒(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

}
