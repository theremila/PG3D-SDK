namespace PGCompany;

internal sealed class DebugLogWindow : BaseDebugWindow
{
	[SerializeField]
	internal LogFullInfoWindow fullInfoWindow; //Field offset: 0x50
	[SerializeField]
	internal UIButton[] buttonsForSetActiveVisible; //Field offset: 0x58
	[SerializeField]
	internal UISprite panel; //Field offset: 0x60
	[SerializeField]
	internal UISprite connectionStatus; //Field offset: 0x68
	[SerializeField]
	internal UISprite visibleButton; //Field offset: 0x70
	[SerializeField]
	internal UIInput findInput; //Field offset: 0x78
	[SerializeField]
	private DynamicStringWrapGrid _openWarLogGrid; //Field offset: 0x80
	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x88
	[SerializeField]
	private DynamicWrapScrollBar wrapScrollBar; //Field offset: 0x90
	private GameObject 丈与丗丙丌丟丄丝七; //Field offset: 0x98
	private BoxCollider 丕丈丞丝丝丞丆丌且; //Field offset: 0xA0
	private int 业且丌丂东且丑不丌; //Field offset: 0xA8
	private Single[] 丙下三且丞与专丕三; //Field offset: 0xB0
	private string 丞丆丈丝丒上丅不丘; //Field offset: 0xB8
	internal IList<String> 三丛上丁丟丁丝与业; //Field offset: 0xC0
	internal IList<String> 丏丄丛丙丐丟丛丙丞; //Field offset: 0xC8
	internal List<且万一丂业且丛上丌> 丑丆丆不丛丅丞丏丛; //Field offset: 0xD0
	internal List<且万一丂业且丛上丌> 世丐丛丛丛丐万东丁; //Field offset: 0xD8
	private bool 丆且万丆东上丒三一; //Field offset: 0xE0
	private bool 丙东专丌丑丑丒东且; //Field offset: 0xE1
	private bool 丑丐七一丆丈东丘丗; //Field offset: 0xE2

	internal LogFullInfoWindow 丏丒丞丄丞丂东丂丑
	{
		internal get { } //Length: 333
	}

	public DebugLogWindow() { }

	public void Clear() { }

	public void CollapsePanel() { }

	public void ExpandPanel() { }

	public void Find() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OpenFullInfoWindow(int 丏丛七专三丕丆世一) { }

	public void SetVisability() { }

	internal LogFullInfoWindow 一丁丙上东丂三丛丝() { }

	internal void 丅世不丌一丗丁丏七() { }

	internal void 不丗一下丐丌丞万丒(Color 下三东上丆三丘丟丈) { }

	private void 专丟与下丁丝丟与丌(bool 不业丈丕下丂丅丑业) { }

	internal void 丝丕丅与丞丐丞且一(且万一丂业且丛上丌 七丗不下丒七七业丐) { }

}
