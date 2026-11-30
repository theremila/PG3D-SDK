//Type is in global namespace

internal sealed class ClanWarV2StartView : PGBehaviour
{
	internal enum 丌三丞世丂丈不丌专 : int
	{
		None = 0,
		RegistrationsClosed = 1,
		WaitingWar = 2,
		WarIsStarted = 3,
	}

	[CompilerGenerated]
	private Action 世丙不专丙业丙上丁; //Field offset: 0x50
	[SerializeField]
	private List<GameObject> notificationButtons; //Field offset: 0x58
	[SerializeField]
	private List<TimerUI> timerUntilRegistrationsStart; //Field offset: 0x60
	[SerializeField]
	private List<TimerUI> timerUntilWarStart; //Field offset: 0x68
	[SerializeField]
	private List<WidgetLayout> widgetLayouts; //Field offset: 0x70
	[SerializeField]
	private GameObject state_RegistrationsClosed; //Field offset: 0x78
	[SerializeField]
	private GameObject state_WaitingWar; //Field offset: 0x80
	[SerializeField]
	private GameObject state_WarIsStarted; //Field offset: 0x88
	private 丌三丞世丂丈不丌专 丑上万东业丐丅三丏; //Field offset: 0x90

	internal event Action 世丙不专丙业丙上丁
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public ClanWarV2StartView() { }

	public void U_GetNotifiedButton() { }

	public void U_GoToWar() { }

	public void U_Hide() { }

	[CompilerGenerated]
	internal void 丂上专丒三三东丗丅(Action 丞丟丟上七丗不下丐) { }

	internal void 三丄丕丟丕三业丞丝() { }

	internal void 上业万丘丆业丑丝丝(丌三丞世丂丈不丌专 丗丁丈丒丕三丗东丅) { }

	[CompilerGenerated]
	internal void 丞丄东丈丁丆丑丆且(Action 丞丟丟上七丗不下丐) { }

}
