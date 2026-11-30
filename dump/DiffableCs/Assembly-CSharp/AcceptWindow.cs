//Type is in global namespace

internal sealed class AcceptWindow : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 与丄丅丑下七不丐丞
	{
		public Action OnSucces; //Field offset: 0x10
		public Action OnCancle; //Field offset: 0x18

		public 与丄丅丑下七不丐丞() { }

		internal void 一丂丐丝业丛业丄丁(object sender, EventArgs e) { }

		internal void 世丐丘一七一丌丛丟(object sender, EventArgs e) { }

	}

	[SerializeField]
	private UILabel labelForText; //Field offset: 0x50
	[SerializeField]
	private UILabel buttonAcceptLabel; //Field offset: 0x58
	[SerializeField]
	private ButtonHandler acceptButton; //Field offset: 0x60
	[SerializeField]
	private ButtonHandler cancleButton; //Field offset: 0x68
	public string installSeasonKey; //Field offset: 0x70
	public string installBundleKey; //Field offset: 0x78
	public string btnInstallBundleKey; //Field offset: 0x80
	public string btnInstallSeasonKey; //Field offset: 0x88
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x90

	public AcceptWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Setup(bool 丟上万三丟丆丏专丙, Action 丁丟且丒丁专上世三, Action 丝丁丑丒业丛且七万) { }

	public void U_BackRequest() { }

}
