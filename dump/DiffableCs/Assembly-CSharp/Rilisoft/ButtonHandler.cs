namespace Rilisoft;

public sealed class ButtonHandler : PGBehaviour
{
	public bool isEnable; //Field offset: 0x50
	public bool noSound; //Field offset: 0x51
	[SerializeField]
	private AudioClip customSound; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler 丑丌七丅丝上万下东; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler 丟不丛一丛专丌且丁; //Field offset: 0x68
	[CompilerGenerated]
	private Action<Boolean> 丞丄专丑业丆丙不丌; //Field offset: 0x70

	public event EventHandler 丑丌七丅丝上万下东
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action<Boolean> 丞丄专丑业丆丙不丌
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler 丟不丛一丛专丌且丁
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool 丐丑丐三丝丐丙丝一
	{
		 get { } //Length: 9
	}

	public ButtonHandler() { }

	[CompilerGenerated]
	public void add_Clicked(EventHandler 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_OnPressed(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_OutUnPress(EventHandler 丞丟丙丅下万丒丙七) { }

	public void ClearEvents() { }

	public void DoClick() { }

	public void ForcedClick() { }

	public bool get_HasClickedHandlers() { }

	private void OnClick() { }

	private void OnPress(bool 丁丟丗丏丑丙七丑不) { }

	[CompilerGenerated]
	public void remove_Clicked(EventHandler 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_OnPressed(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_OutUnPress(EventHandler 丞丟丙丅下万丒丙七) { }

	internal void 丆丌不丗丙丆且且业(bool 丗三丛丄与丁丆丗丆) { }

}
