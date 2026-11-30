namespace Rilisoft;

public sealed class ButtonHandler : PGBehaviour
{
	public bool isEnable; //Field offset: 0x50
	public bool noSound; //Field offset: 0x51
	[SerializeField]
	private AudioClip customSound; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler 丁丝丟下丐丅丐上丕; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler 七丘丘丅丕丆丌丟三; //Field offset: 0x68
	[CompilerGenerated]
	private Action<Boolean> 丁丁丒且万丕丒一丞; //Field offset: 0x70

	public event Action<Boolean> 丁丁丒且万丕丒一丞
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler 丁丝丟下丐丅丐上丕
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler 七丘丘丅丕丆丌丟三
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool 丂丝丁东丒三丆上丕
	{
		 get { } //Length: 9
	}

	public ButtonHandler() { }

	[CompilerGenerated]
	public void add_Clicked(EventHandler 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_OnPressed(Action<Boolean> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_OutUnPress(EventHandler 丞丟丟上七丗不下丐) { }

	public void ClearEvents() { }

	public void DoClick() { }

	public void ForcedClick() { }

	public bool get_HasClickedHandlers() { }

	private void OnClick() { }

	private void OnPress(bool 丅丅丏丟七丐下丘丘) { }

	[CompilerGenerated]
	public void remove_Clicked(EventHandler 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_OnPressed(Action<Boolean> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_OutUnPress(EventHandler 丞丟丟上七丗不下丐) { }

	internal void 丑丆一与丏东业丏一(bool 丄丌万一专丁丆丕丄) { }

}
