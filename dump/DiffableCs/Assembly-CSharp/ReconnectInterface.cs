//Type is in global namespace

public class ReconnectInterface : MonoBehaviour
{
	public ButtonHandler cancelButtonHandler; //Field offset: 0x20
	public UIButton buttonCancel; //Field offset: 0x28
	public UILabel descriptionLabel; //Field offset: 0x30
	public GameObject matchFoundPanel; //Field offset: 0x38
	public GameObject matchAgainPanel; //Field offset: 0x40
	public UITexture backgroundUITexture; //Field offset: 0x48
	[SerializeField]
	private PenaltyConfirmDialog confirmDialog; //Field offset: 0x50
	[SerializeField]
	private Camera _camera; //Field offset: 0x58
	private UIPanel[] 丄丌丑业丌东丝丐且; //Field offset: 0x60
	private bool 业与丘丘下丒丘丄丒; //Field offset: 0x68
	private Action 丂上万丂丆丗东丌丛; //Field offset: 0x70
	private Action 与上东业丟丅丒丈且; //Field offset: 0x78

	public ReconnectInterface() { }

	private void Awake() { }

	public void Hide() { }

	public void ShowDescriptionLabel(string 三上上丒东丘丝一丅) { }

	private void Update() { }

	internal void 丆世且丟丟丙丑丕丛() { }

	internal bool 三丆丄丁业丏丅丕丆() { }

	internal void 丌东丟七与不东丛丞(bool 世与丈丙丁不丑且丏 = true) { }

	internal void 不丁丐万丐丝下万七() { }

	private bool 丐丗丝丅丄与东丅丗() { }

	internal void 丙丌丁丒丄下专丑下(Action 丏世专丕丏丞丟丅丈, Action 且丂与丒一下七一丏) { }

}
