namespace PGCompany.AuthorizationScene;

internal class AuthInterfaceController : MonoBehaviour
{
	public enum 丅三丌一丅丁丏丟丘 : int
	{
		None = 0,
		NoNetworkConnection = 1,
		NoSocketConnection = 2,
	}

	[CompilerGenerated]
	private AuthSceneState <丑丂丘丛三丐丘丄不>k__BackingField; //Field offset: 0x20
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
	private List<String> 下丅东丐与丒丈丈丗; //Field offset: 0x80
	[CompilerGenerated]
	private Action 丈丗七丐丌丞不丅业; //Field offset: 0x88
	[CompilerGenerated]
	private Action 丞丘三丗专丂三丂上; //Field offset: 0x90
	[CompilerGenerated]
	private Action 丄且东七丌世丘丕丂; //Field offset: 0x98
	[CompilerGenerated]
	private Action 东不丆丒丐丆不丆万; //Field offset: 0xA0
	[CompilerGenerated]
	private Action 三一七七丗丝专三一; //Field offset: 0xA8

	internal event Action 丄且东七丌世丘丕丂
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 丈丗七丐丌丞不丅业
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 三一七七丗丝专三一
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 东不丆丒丐丆不丆万
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 丞丘三丗专丂三丂上
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal AuthSceneState 丏丏丁不下专且丆东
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

	internal void 一丌七丙三丙且丛丅() { }

	[CompilerGenerated]
	internal void 丄与丑丄丌丙世万丙(Action 丞丟丙丅下万丒丙七) { }

	private void 丅世丛且丌丅丗丌不() { }

	private void 丆一丕丂丏丘丈丝丝() { }

	[CompilerGenerated]
	internal void 丆万丗丝丁丛与丈丞(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丈世丏丗丟丝且下专(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 三业丟丘丅丕一万东(Action 丞丟丙丅下万丒丙七) { }

	private void 上三万丟丞丄丄丏丈(bool 世与与下不三丗丙丌) { }

	internal void 上下丈专一丟万丐丈(int 丏丙丙与丐丈七丙丆) { }

	[CompilerGenerated]
	internal void 下丄丘三一丅丂丆丝(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丌一丕丐丝丌万下丆(bool 丌丐与丅专七丞与丄) { }

	[CompilerGenerated]
	internal void 不丕一丁丏丒丒丁丌(Action 丞丟丙丅下万丒丙七) { }

	internal void 丐丞丗丟丂丛丐万丕(丅三丌一丅丁丏丟丘 丟一且丗丂丙丝东丂) { }

	[CompilerGenerated]
	internal void 丒万丄丑丒丆丟与丏(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丒三三丈业丙且丌丝(AuthSceneState 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal AuthSceneState 专业一丄丅丌丑丄丏() { }

	private void 丗万一丆下丘一丕丟() { }

	internal void 丗东下七万与丆七丘(AuthSceneState 丒丕三丗七且丑丄且) { }

	[CompilerGenerated]
	internal void 丕丛与丄七三万丂丛(Action 丞丟丙丅下万丒丙七) { }

	private void 世丗丅丅丑丞万丑下() { }

	private void 丙丐丙丟丐丗丑一丅() { }

	private void 丛丂丛世丈丟七丗丁() { }

	[CompilerGenerated]
	internal void 丛丑上丕一丆上万上(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丞业与下丞丙七丅丌(Action 丞丟丙丅下万丒丙七) { }

	private void 丟上万一七丕东不丆() { }

}
