namespace PGCompany.InfoWindows.ReportSystem;

internal sealed class ReportPlayerHeaderPanel : MonoBehaviour
{
	[SerializeField]
	private UILabel playerNameLabel; //Field offset: 0x20
	[SerializeField]
	private ButtonHandler cheatingButton; //Field offset: 0x28
	[SerializeField]
	private ButtonHandler inappropriateButton; //Field offset: 0x30
	[SerializeField]
	private ButtonHandler cancelButton; //Field offset: 0x38
	[SerializeField]
	private ReportPlayerReasonPanel reportPlayerReasonPanel; //Field offset: 0x40
	private IReadOnlyList<丈丄丐业一下丝一且> 丂丕丌世丌丁丒世三; //Field offset: 0x48
	private IReadOnlyList<丈丄丐业一下丝一且> 丏丞丏丞三丘丝丏且; //Field offset: 0x50
	private Func<且丗丆丗丝上丞世丞, Boolean> 丆丑丗丞上丈三丅业; //Field offset: 0x58
	private Action<List`1<String>> 丒与丗与丒丝丞七丅; //Field offset: 0x60
	private int 丙与与丄业丆与丛一; //Field offset: 0x68
	private Action 丗丅专下业丏丏丗七; //Field offset: 0x70

	public ReportPlayerHeaderPanel() { }

	public void OnEnable() { }

	public void SetInitialData(IReadOnlyList<丈丄丐业一下丝一且> 且丟一世专丒东丐万, IReadOnlyList<丈丄丐业一下丝一且> 东丑丒下世丅丘专丝, Func<且丗丆丗丝上丞世丞, Boolean> 丆且丈不丄丁丂丙丗, Action<List`1<String>> 且丏上丆一丏三丆丌, Action 丄丟上丘丗下丟丁一) { }

	public void SetLocalization(string 上丗一丄三一丂三丐) { }

	public void SetReportLeftCount(int 下下业丒世丙三专丑) { }

	private void 七丏业丟丒世丗三丂(object 且下世丛东丝丟丘丂, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丄七业万不东丄东万(object 且下世丛东丝丟丘丂, EventArgs 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	private void 丆世业业一专且丘东(object 且下世丛东丝丟丘丂, EventArgs 且下世丛东丝丟丘丂) { }

	private void 丌丗丈上与丄万丞丙(且丗丆丗丝上丞世丞 七丅下丐丆丒丞丛丄, IReadOnlyList<丈丄丐业一下丝一且> 上丗丝万七丅丏万且) { }

	private void 东世丅业不业丏丛东(List<String> 与丘不七一丟丆丘丑) { }

	private void 丞丏丐不丝丑上七万() { }

}
