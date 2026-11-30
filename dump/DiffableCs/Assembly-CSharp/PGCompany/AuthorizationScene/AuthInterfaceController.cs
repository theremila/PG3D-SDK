namespace PGCompany.AuthorizationScene;

internal class AuthInterfaceController : MonoBehaviour
{
	public enum 丗丈下与丑七丐丞丌 : int
	{
		None = 0,
		NoNetworkConnection = 1,
		NoSocketConnection = 2,
	}

	[CompilerGenerated]
	private AuthSceneState <丏专丙丙丅世丌专丂>k__BackingField; //Field offset: 0x20
	[SerializeField]
	internal Transform UpdateBannerPoint; //Field offset: 0x28
	[SerializeField]
	private AccountBlockedWindow _bannedGO; //Field offset: 0x30
	[SerializeField]
	private AccountDeletedWindow _deletedGO; //Field offset: 0x38
	[Header("Окно при подключении такого же ID")]
	[SerializeField]
	private GameObject _reconnectWindow; //Field offset: 0x40
	[Header("Окно при отсутствии интернета")]
	[SerializeField]
	private GameObject _reconnectOrOfflineWindow; //Field offset: 0x48
	[Header("Окно при плоблемами с нашим сервером")]
	[SerializeField]
	private GameObject _reconnectOrOfflineWindowSocket; //Field offset: 0x50
	[Header("Окно ожидания в очереди")]
	[SerializeField]
	private GameObject _queueWindow; //Field offset: 0x58
	[SerializeField]
	private UILabel _queueWindowPlaceLabel; //Field offset: 0x60
	[SerializeField]
	private TimerUI _queueWindowRetryTimer; //Field offset: 0x68
	[Header("Кнопки офлайна. См. подсказку")]
	[SerializeField]
	[Tooltip("Эти кнопки становятся неактивными через код.")]
	private List<GameObject> _offlineButtonsForRealtimeDisabling; //Field offset: 0x70
	[SerializeField]
	private string _inactiveButtonSpriteName; //Field offset: 0x78
	private List<String> 丙丕世下丘丑与不业; //Field offset: 0x80
	[CompilerGenerated]
	private Action 丐丄丑丞丅丘丏丟丏; //Field offset: 0x88
	[CompilerGenerated]
	private Action 三丐七下业丅丑丐丙; //Field offset: 0x90
	[CompilerGenerated]
	private Action 丙丑丈丕丙丈丟业丄; //Field offset: 0x98
	[CompilerGenerated]
	private Action 东丌丑下与东丑东丑; //Field offset: 0xA0
	[CompilerGenerated]
	private Action 丐丆丝三丈万丅丛世; //Field offset: 0xA8

	internal event Action 三丐七下业丅丑丐丙
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 丐丄丑丞丅丘丏丟丏
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 丐丆丝三丈万丅丛世
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 丙丑丈丕丙丈丟业丄
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 东丌丑下与东丑东丑
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal AuthSceneState 丌三丞世丂丈不丌专
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public AuthInterfaceController() { }

	public void OnGoOfflineClick() { }

	public void OnReconnectClick() { }

	public void U_ExitApp() { }

	[CompilerGenerated]
	internal void 一上业丗丁丞三丄丝(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丁丄一丈丑丟丄万丑(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丁世丆与一下且丛丞(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 七丁丏丏丝丆丑丄不(Action 丞丟丟上七丗不下丐) { }

	private void 丄与丘一万丄丈专丛() { }

	[CompilerGenerated]
	internal void 丄丒丅业不丑丑丕丛(Action 丞丟丟上七丗不下丐) { }

	private void 丆丗下七下与丐丝丏() { }

	private void 万丄下丏丂上专一三() { }

	[CompilerGenerated]
	internal void 万东上东丟业万丅七(Action 丞丟丟上七丗不下丐) { }

	private void 丈丈三业丗丌七专东() { }

	[CompilerGenerated]
	internal void 三丛丑与与丗丟丕三(Action 丞丟丟上七丗不下丐) { }

	internal void 上丂丑丈丟万丙万丐() { }

	private void 上丛丌上丌丂东七世() { }

	internal void 丏丁世一丄丏与丏丘(AuthSceneState 丗丁丈丒丕三丗东丅) { }

	[CompilerGenerated]
	private void 丒丈丙万丘上丑丅丈(bool 丆七丛丑丟丌丈丈丞) { }

	private void 丒丘丂七业丄万东丗() { }

	private void 且专丂丈不丟丝丗七(bool 丘三丙上丈丐丂丌丆) { }

	[CompilerGenerated]
	internal AuthSceneState 丕丂丒丌丅专丅东业() { }

	[CompilerGenerated]
	internal void 丕丐业且丄丗丛专丌(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丕丟丅不丕七丟丆丞(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 世丏丞不万下三世丄(AuthSceneState 丞丟丟上七丗不下丐) { }

	internal void 丘丆万七且业丌丐一(int 丗上东业万万丕三专) { }

	internal void 丛丞业且丌上丈东丐(丗丈下与丑七丐丞丌 下丕丕下丕丌丑丂丝) { }

	private void 丝上万丟丅丘世丛丆() { }

	[CompilerGenerated]
	internal void 丞不丄万丌丂万丆丄(Action 丞丟丟上七丗不下丐) { }

}
