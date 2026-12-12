//Type is in global namespace

internal sealed class PrivateClanChatController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Boolean> <>9__34_0; //Field offset: 0x8
		public static Comparison<丌丅丄七丙丅三丝业> <>9__53_0; //Field offset: 0x10
		public static Comparison<Transform> <>9__53_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int 丑丁与世丒与上丁丂(丌丅丄七丙丅三丝业 x, 丌丅丄七丙丅三丝业 y) { }

		internal bool 丙东丘与上业丅上丂(string x) { }

		internal int 业丟业丂丘丐丂丝下(Transform x, Transform y) { }

	}

	[CompilerGenerated]
	private sealed class 与与丄下丆不丗丞下 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 与与丄下丆不丗丞下(int <>1__state) { }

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
	private sealed class 丛丅丒业丈万与丄七 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丛丅丒业丈万与丄七(int <>1__state) { }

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

	internal static PrivateClanChatController 丑一三丏不丞上丅万; //Field offset: 0x0
	[SerializeField]
	private GameObject _playerUiPrefab; //Field offset: 0x50
	[SerializeField]
	private GameObject _messageUiPrefab; //Field offset: 0x58
	internal GameObject 丗世东万丑三七三东; //Field offset: 0x60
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
	private bool 丝不一丟丈丌丈七与; //Field offset: 0xF0
	public bool _isBoughtSmile; //Field offset: 0xF1
	private float 丑丆丟丏丅丂丆丌业; //Field offset: 0xF4
	private float 三东且东丕丆七丒丑; //Field offset: 0xF8
	private float 三一三丅丑丏丆七丝; //Field offset: 0xFC
	private float 丑一丐丒丗丕丅丙专; //Field offset: 0x100
	private List<String> 丛业三丁丄丞专东丛; //Field offset: 0x108
	private FriendPrevInChatItem 丆万世与丂丝三不丞; //Field offset: 0x110
	private List<丌丅丄七丙丅三丝业> 丁七上丛丙丈丌上丐; //Field offset: 0x118
	private List<PrivateMessageItem> 丘丑上丙丒丈丒丞丒; //Field offset: 0x120
	private UISprite 丕丑万丅不不丄丂丘; //Field offset: 0x128
	private UIWidget 丞与东丛丐业丘丈丆; //Field offset: 0x130
	private bool 三与丈丁不三丑丈不; //Field offset: 0x138

	internal FriendPrevInChatItem 丁丑丐丅丈丄丗丏丏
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

	public void SendSmile(string 三丘万世丕丄且三丅) { }

	public void SetSelectedPlayer(string 且三丒三丑丗下万业, bool 丂丙丌丞丏丕丅丑丐 = true) { }

	public void ShowSmilePannelOnClick() { }

	private void Update() { }

	public void UpdateFriendItemsInfoAndSort() { }

	private void 一下万丁上丈万上且() { }

	private void 丅丈丐丙丝丈丆东丄() { }

	internal bool 丅丞三丒丕丁七东七() { }

	private void 丆三丒丂丛丏世丞丑(string 丞丄丂专丈东丄丐丐, 丌丅丄七丙丅三丝业 丟东东丟丗丛丝世丐) { }

	internal void 下丁七一且丕丏丞业() { }

	private void 下丈世丝丅一丘丝丝(PrivateMessageItem 丝丌专丛丅丗丝丐丝) { }

	[IteratorStateMachine(typeof(与与丄下丆不丗丞下))]
	private IEnumerator 下丝下与丅丘丒丕丄() { }

	private void 丌丞与三不且丛七丝() { }

	private void 不丁丘与且丟七丘丏() { }

	private void 与丕丕上丌三上专万() { }

	private void 丏三丝专东上丁丄丒(string 世丕丈丕丌一三丙丏) { }

	[IteratorStateMachine(typeof(丛丅丒业丈万与丄七))]
	private IEnumerator 丏上丙丑三丐丞丑丕() { }

	private string 丐且丒不丑世丒丙丒(DateTime 丐丂七业万万世且三) { }

	private void 丑丈且丝上三下三丆() { }

	private void 专丁丅与丑丕丏丁三(float 丞不丞丞七丒专世丙) { }

	private void 专丄三丏丐世万上丌() { }

	private void 且丟丑与丂丘不丛丗() { }

	private void 世丂丞业丝丛且丁不(FriendPrevInChatItem 丌业东三丑丝业丗三) { }

	private void 世丑丕丂世丌丙丗丁() { }

	private void 丙万一丌东丈丒与丆() { }

	private void 丙丐丑丄世上丐丄丙(GameObject 丂丄丝丂业一丝丆丟, int 丗一一丙丁丏万不七, int 七丑丁不一丂丑丒东) { }

	internal FriendPrevInChatItem 东万丏丞不东世丐专() { }

	private int 丞丑丝东下丝丝丁丝(string 丛丟丆丅丆丞丟丗丁, string 世下业丈东丟万丝丂) { }

}
