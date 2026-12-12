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
	private EventHandler 丑丌七丅丝上万下东; //Field offset: 0x48

	public event EventHandler 丑丌七丅丝上万下东
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	private bool 不不且丗丐与不万业
	{
		private get { } //Length: 240
		private set { } //Length: 251
	}

	public bool 丐丑丐三丝丐丙丝一
	{
		 get { } //Length: 9
	}

	private Collider 丙丅丝一一丈丝上下
	{
		private get { } //Length: 77
	}

	public ButtonSwitch() { }

	[CompilerGenerated]
	public void add_Clicked(EventHandler 丞丟丙丅下万丒丙七) { }

	public void DoClick() { }

	public bool get_HasClickedHandlers() { }

	private void OnClick() { }

	[CompilerGenerated]
	public void remove_Clicked(EventHandler 丞丟丙丅下万丒丙七) { }

	public void Switch(bool 丗三丛丄与丁丆丗丆) { }

	private bool 万不丙丄丒丕丒丝丆() { }

	private void 丌下上丂丌东丅丒丘(bool 丞丟丙丅下万丒丙七) { }

	private Collider 业丟丗上丆丝丁丏不() { }

}
