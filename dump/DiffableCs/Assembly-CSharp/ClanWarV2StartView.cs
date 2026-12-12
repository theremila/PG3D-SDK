//Type is in global namespace

internal sealed class ClanWarV2StartView : PGBehaviour
{
	internal enum 丏丏丁不下专且丆东 : int
	{
		None = 0,
		RegistrationsClosed = 1,
		WaitingWar = 2,
		WarIsStarted = 3,
	}

	[CompilerGenerated]
	private Action 丞七丆丂下丁丟下丂; //Field offset: 0x50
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
	private 丏丏丁不下专且丆东 丟丛丁丄一丗东七丁; //Field offset: 0x90

	internal event Action 丞七丆丂下丁丟下丂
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
	internal void 丂一丄业丁丆世丄丟(Action 丞丟丙丅下万丒丙七) { }

	internal void 丂三丁丗丘丛与下丁(丏丏丁不下专且丆东 丒丕三丗七且丑丄且) { }

	internal void 丒丁万丄与丕一专丆() { }

	[CompilerGenerated]
	internal void 业丙丆丌丟丏丘丈丕(Action 丞丟丙丅下万丒丙七) { }

}
