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
	private IReadOnlyList<丒丑三一丗专丒丗与> 丙丒丞丐丕丄七丅丝; //Field offset: 0x48
	private IReadOnlyList<丒丑三一丗专丒丗与> 丆丌专丅丒丘丌丗丆; //Field offset: 0x50
	private Func<丂与丌丌七丏丒万七, Boolean> 与丄丟丒丘业不世丌; //Field offset: 0x58
	private Action<List`1<String>> 东下丂丙与世不丝丄; //Field offset: 0x60
	private int 丂丘丏万一丈且丐上; //Field offset: 0x68
	private Action 丛七丆丒东下丐丟丆; //Field offset: 0x70

	public ReportPlayerHeaderPanel() { }

	public void OnEnable() { }

	public void SetInitialData(IReadOnlyList<丒丑三一丗专丒丗与> 丏下丝丗专与业下丐, IReadOnlyList<丒丑三一丗专丒丗与> 丗丛丗丗上业丞业东, Func<丂与丌丌七丏丒万七, Boolean> 丗且丏三上丆东下业, Action<List`1<String>> 丛三丘业丄一丄丁丑, Action 且丅不业丝东丒丙专) { }

	public void SetLocalization(string 丑丏丝丛丌东丄丛丁) { }

	public void SetReportLeftCount(int 丐万丏七丑丂丈丅丆) { }

	private void 七丙且丁下丄万丗东(丂与丌丌七丏丒万七 专下一丛丙丌东丁丅, IReadOnlyList<丒丑三一丗专丒丗与> 丗不专下丒丗丞丝丄) { }

	[CompilerGenerated]
	private void 丄丛丝丏丈丒丙丟丆(object 丏丙下下万世丒丏七, EventArgs 丏丙下下万世丒丏七) { }

	private void 丆业七与丌专且一丘(object 丏丙下下万世丒丏七, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 上丕万万下三丒专东(List<String> 丁丞业东东丞不丝丗) { }

	private void 丒丝丐丂丐丙丏丕丑() { }

	private void 丛丐丟世一丄丙丝世(object 丏丙下下万世丒丏七, EventArgs 三丆专丒丆丙丗丕上) { }

}
