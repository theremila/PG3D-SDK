//Type is in global namespace

internal sealed class PrivateClanChatController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Boolean> <>9__34_0; //Field offset: 0x8
		public static Comparison<丁东丐丐万上丒三丌> <>9__53_0; //Field offset: 0x10
		public static Comparison<Transform> <>9__53_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丏丅东东七丗丁丒丅(string x) { }

		internal int 丏丏丅丙与不丆丘上(丁东丐丐万上丒三丌 x, 丁东丐丐万上丒三丌 y) { }

		internal int 东世且丞丌丌丈业丗(Transform x, Transform y) { }

	}

	[CompilerGenerated]
	private sealed class 丆丄专丂东与世下丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PrivateClanChatController <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丆丄专丂东与世下丄(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 东丄丙专丁丟丈丑东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PrivateClanChatController <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 东丄丙专丁丟丈丑东(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal static PrivateClanChatController 丒丘丆丒丟丕万东东; //Field offset: 0x0
	[SerializeField]
	private GameObject _playerUiPrefab; //Field offset: 0x50
	[SerializeField]
	private GameObject _messageUiPrefab; //Field offset: 0x58
	internal GameObject 丝丁丒东丟一丁丂丂; //Field offset: 0x60
	[SerializeField]
	private Transform _leftInputAnchor; //Field offset: 0x68
	[SerializeField]
	private Transform bottomAnchor; //Field offset: 0x70
	[SerializeField]
	private UIPanel _playersScrollPanel; //Field offset: 0x78
	[SerializeField]
	private UIWrapContent _playersWrapContent; //Field offset: 0x80
	[SerializeField]
	private UIScrollView _playersScrollView; //Field offset: 0x88
	public string SelectedPlayerID; //Field offset: 0x90
	[SerializeField]
	private UIPanel _messagesScrollPanel; //Field offset: 0x98
	[SerializeField]
	private UITable _messagesTable; //Field offset: 0xA0
	[SerializeField]
	private UIScrollView _messegesScrollView; //Field offset: 0xA8
	[SerializeField]
	private MyUIInput _sendMessageInput; //Field offset: 0xB0
	[SerializeField]
	private UIButton _sendMessageButton; //Field offset: 0xB8
	[SerializeField]
	private UIPanel _smilesPanel; //Field offset: 0xC0
	[SerializeField]
	private Transform _smilesButtonsContainer; //Field offset: 0xC8
	[SerializeField]
	private Transform _smilePanelTransform; //Field offset: 0xD0
	[SerializeField]
	private GameObject _showSmileButton; //Field offset: 0xD8
	[SerializeField]
	private GameObject _hideSmileButton; //Field offset: 0xE0
	[SerializeField]
	private GameObject _buySmileButton; //Field offset: 0xE8
	private bool 与丟丛万世丌丐丄不; //Field offset: 0xF0
	public bool _isBoughtSmile; //Field offset: 0xF1
	private float 丗不丐三丒丛且丕丆; //Field offset: 0xF4
	private float 丅下丈万东下丅丁丐; //Field offset: 0xF8
	private float 万丌业丐丁丘丁专丅; //Field offset: 0xFC
	private float 三丈丐不丗丑与丐丟; //Field offset: 0x100
	private List<String> 丐万丂丑丕与丗丝与; //Field offset: 0x108
	private FriendPrevInChatItem 丏丏且世丝丒三东下; //Field offset: 0x110
	private List<丁东丐丐万上丒三丌> 丙三丏丑丁专不东东; //Field offset: 0x118
	private List<PrivateMessageItem> 丛丝丂丞一一世丂专; //Field offset: 0x120
	private UISprite 世三与万丅丆万丄丑; //Field offset: 0x128
	private UIWidget 丂丌丈丞丞丕三万上; //Field offset: 0x130
	private bool 东七丟丅丝丝丏一丝; //Field offset: 0x138

	internal FriendPrevInChatItem 丈丄三丅丈下丙七丅
	{
		internal get { } //Length: 8
	}

	private static PrivateClanChatController() { }

	public PrivateClanChatController() { }

	private void Awake() { }

	public void BuySmileOnClick() { }

	public void HideSmilePannel() { }

	public void HideSmilePannelOnClick() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnKeyboardHide() { }

	public void OnKeyboardVisible() { }

	public void SendMessageFromInput() { }

	public void SendPrivateMessage() { }

	public void SendSmile(string 丈丞丐且丛万丗丈丅) { }

	public void SetSelectedPlayer(string 与不丘丛与丟且丏三, bool 下七丄丆丂上丁丈且 = true) { }

	public void ShowSmilePannelOnClick() { }

	private void Update() { }

	public void UpdateFriendItemsInfoAndSort() { }

	private void 一丁丁与东丗丙东丂() { }

	private void 一丙丞七丈丛丞东丛(float 与下丐丆丒与丁丆丙) { }

	private void 丂业丏丑丌丄丄丁丗(PrivateMessageItem 且丒丛丄丝七丏丛丏) { }

	private void 丄且丆且不丆丌专七() { }

	private int 丆丅与与丝丈丁一丞(string 丈丞丗丞丞丂世丆丒, string 丅三丟丌不丙丙丆世) { }

	private void 上丆丒丟丝丟丞丞七() { }

	private void 下专丟丆丒丆丝世且() { }

	private void 与七丈丈丒丙上且东() { }

	private void 与丒丌不丒丟业丆丏(GameObject 上且不丌万丒丛一丆, int 丁三丗丆丄业丏丅丗, int 下丑丈丄丒丈丁丌三) { }

	private void 与丞下丐丟东专丛丑(string 万下专丌丙丕丘丝丞) { }

	private void 丏万下三丕丘丙世丕() { }

	private void 丏不万丐万丗丗丁丅() { }

	[IteratorStateMachine(typeof(东丄丙专丁丟丈丑东))]
	private IEnumerator 丑丕丁丑丁业丈七丏() { }

	private string 丒丌丆丄世丟丒七丝(DateTime 与丄丂丅不东丄丛三) { }

	private void 丒丘业丐丗丞丈丛丞() { }

	private void 丗上专丝丈专七丟丘(FriendPrevInChatItem 七不三丈与丁丗丐与) { }

	private void 且上丗上丄东三丙丘(string 丒丗丅丈丄丛丕七丛, 丁东丐丐万上丒三丌 七丗不下丒七七业丐) { }

	[IteratorStateMachine(typeof(丆丄专丂东与世下丄))]
	private IEnumerator 世与丑丂丁丆丏丌丄() { }

	internal bool 丙丙丕丛丐专世一丕() { }

	internal FriendPrevInChatItem 丛丟丘丙且丘丒三丄() { }

	internal void 丞与专丘丐丘不丈三() { }

	private void 丞丙丞丒丘丄丑丏丁() { }

	private void 丟丗丈丛丌且丌丈一() { }

}
