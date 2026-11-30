//Type is in global namespace

public class ButtonSwitch : MonoBehaviour
{
	[Header("GO to show when enabled")]
	[SerializeField]
	private GameObject enabledGo; //Field offset: 0x20
	[Header("GO to show when disabled")]
	[SerializeField]
	private GameObject disbledGo; //Field offset: 0x28
	[Header("Does button should play click sound?")]
	[SerializeField]
	private bool noSound; //Field offset: 0x30
	[Header("Должна ли кнопка нажиматься сама или активироваться из кода")]
	[SerializeField]
	private bool isAutomatic; //Field offset: 0x31
	[SerializeField]
	private UITweener tweenOn; //Field offset: 0x38
	[SerializeField]
	private UITweener tweenOff; //Field offset: 0x40
	[CompilerGenerated]
	private EventHandler 丁丝丟下丐丅丐上丕; //Field offset: 0x48

	public event EventHandler 丁丝丟下丐丅丐上丕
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

	private bool 丐丘丗三七与世丁一
	{
		private get { } //Length: 240
		private set { } //Length: 251
	}

	private Collider 丕丈丞丝丝丞丆丌且
	{
		private get { } //Length: 77
	}

	public ButtonSwitch() { }

	[CompilerGenerated]
	public void add_Clicked(EventHandler 丞丟丟上七丗不下丐) { }

	public void DoClick() { }

	public bool get_HasClickedHandlers() { }

	private void OnClick() { }

	[CompilerGenerated]
	public void remove_Clicked(EventHandler 丞丟丟上七丗不下丐) { }

	public void Switch(bool 丄丌万一专丁丆丕丄) { }

	private bool 丁丈世丟且丅丄丒不() { }

	private Collider 七丐丙丝世丘世不东() { }

	private void 丞丘丌不丆丒东丂业(bool 丞丟丟上七丗不下丐) { }

}
