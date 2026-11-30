//Type is in global namespace

internal sealed class ClanStartGui_v2 : ClanMainSearchGui
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GameObject> <>9__49_0; //Field offset: 0x8
		public static Action<GameObject> <>9__50_0; //Field offset: 0x10
		public static Action<GameObject> <>9__53_0; //Field offset: 0x18
		public static Action <>9__67_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void 丅丘丌一丐世丌业丟(GameObject i) { }

		internal void 丕不丕丐丅一与丒丑(GameObject i) { }

		internal void 世丅万丆丂丆业丏丙() { }

		internal void 丙丝与丙与丈与丒专(GameObject i) { }

	}

	[CompilerGenerated]
	private sealed class 丁丂丑丙下丒上东丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		public ClanStartGui_v2 <>4__this; //Field offset: 0x28
		private Task<上丟丏丝丛丕业丅上> <findClanServerTask>5__2; //Field offset: 0x30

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
		public 丁丂丑丙下丒上东丝(int <>1__state) { }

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
	private sealed class 与丄丒丅丟丘丝丞丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanStartGui_v2 <>4__this; //Field offset: 0x20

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
		public 与丄丒丅丟丘丝丞丌(int <>1__state) { }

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
	private static ClanStartGui_v2 <专业东丑丐丘丈丞丟>k__BackingField; //Field offset: 0x0
	internal static bool 丗七丏丆东丁丙丅丟; //Field offset: 0x8
	private bool 丅世专丌且一且丞丟; //Field offset: 0x50
	private List<丞下且丐丈丙业下万> 丕万三东丕丗丂业下; //Field offset: 0x58
	private List<丞下且丐丈丙业下万> 丆丘丁与丝与丄丛且; //Field offset: 0x60
	private ClanSearchWrapGridItem 丟丁一丌世丛丘专万; //Field offset: 0x68
	private string 万丛丘丅丞丁丁丕丝; //Field offset: 0x70
	private List<丝丈三七丈上一上丂> 三丏下丗丕三丆丑丁; //Field offset: 0x78
	private List<String> 世丙丄万丌且丁业且; //Field offset: 0x80
	private bool 丅业丁丆丙丑丆业丟; //Field offset: 0x88
	private bool 世三丑丈丒丂丄丄丅; //Field offset: 0x89
	private Action 东丙丄不丂丁一丂与; //Field offset: 0x90
	private bool 丛丄上专丂丄丑丘丑; //Field offset: 0x98
	private Coroutine 丅与三不丝丄丞与丒; //Field offset: 0xA0
	private long 与丗丝丄丑与丌丟且; //Field offset: 0xA8
	private Coroutine 丄丁丕丁且上丞丄一; //Field offset: 0xB0
	private CancellationTokenSource 丄七丌丌丙丅丂丅丒; //Field offset: 0xB8
	[SerializeField]
	private SimpleBunner _findAndJoinClanAwaitBanner; //Field offset: 0xC0
	[SerializeField]
	private UILabel searchInfoMessageLabel; //Field offset: 0xC8
	[SerializeField]
	private UILabel ClanCreateButtonText; //Field offset: 0xD0
	[SerializeField]
	private UILabel DescriptionLabel; //Field offset: 0xD8
	[SerializeField]
	private PopupList chooseRegionPopup; //Field offset: 0xE0
	[SerializeField]
	private GameObject searchForRegionIsEmptyGameObject; //Field offset: 0xE8
	[SerializeField]
	private UIButton searchWorldwideButton; //Field offset: 0xF0
	[Header("Search")]
	[SerializeField]
	private GameObject searchTabContainer; //Field offset: 0xF8
	[SerializeField]
	private UIInput searchInput; //Field offset: 0x100
	[SerializeField]
	private UIToggle searchToggleButton; //Field offset: 0x108
	[SerializeField]
	private DynamicWrapGrid searchWrapGrid; //Field offset: 0x110
	[Header("Request clan")]
	[SerializeField]
	private GameObject joinRequestDialogObj; //Field offset: 0x118
	[SerializeField]
	private UIInput joinRequestMessageInput; //Field offset: 0x120
	[SerializeField]
	private LoadingButton joinRequestSendButton; //Field offset: 0x128
	[Header("Invites GUI")]
	[SerializeField]
	private UILabel invitesInfoMessageLabel; //Field offset: 0x130
	[SerializeField]
	private GameObject invitesNotif; //Field offset: 0x138
	[SerializeField]
	private GameObject invitesTab; //Field offset: 0x140
	[SerializeField]
	private DynamicWrapGrid invitesWrapGrid; //Field offset: 0x148
	[Header("Hard interface disabled")]
	[SerializeField]
	private List<GameObject> disabledUnHardUI; //Field offset: 0x150
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x158

	private bool 与上丂不专且丁上丗
	{
		private get { } //Length: 8
		private set { } //Length: 7
	}

	internal static ClanStartGui_v2 丒丘丆丒丟丕万东东
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public ClanStartGui_v2() { }

	private void Awake() { }

	public void BackToSearchTab() { }

	public void ForceShowTutorial() { }

	public virtual void JoinClanFromSearch(string 丁不丛业丏丄丗且东) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnSearchInputSubmit() { }

	public void OpenInvitesTab() { }

	public virtual void ShowJoinRequestDialogFromSearch(ClanSearchWrapGridItem 东与丙丟业下丑丗七) { }

	public void U_BackRequest() { }

	public void U_BackRequest_RequestWindow() { }

	public void U_CancelFindAndJoinClan() { }

	public void U_ClearSearchInput() { }

	public void U_CloseFindAndJoinClanWindow() { }

	public void U_CloseJoinRequstDialogClick() { }

	public void U_CreateClick() { }

	public void U_FindAndJoinClan() { }

	public void U_SearchClansWithAnyRegion() { }

	public void U_SendJoinRequestButtonClick() { }

	private void 一丈丏丙专丏丛丒丑() { }

	private bool 一世三丈丄丞丂丒且() { }

	private void 一丙丁专丁丏丂丙丟() { }

	private void 丁丆丐丆业专下丙不() { }

	private void 丂丂丝业丟丛世丏东() { }

	[CompilerGenerated]
	private void 丄丌丐丏丒丝丁东丆() { }

	private void 丄专丌丅丄丘丄业世() { }

	private void 丄丕丞不与丟三丗丁() { }

	private void 丄丞丒丅世下上上丛() { }

	private void 丅丌丙丝丗丗下丗丑(int 丒丟专丞丆丏与下业, string 丗不专下丒丗丞丝丄) { }

	private void 丆丑丆丞丘丑丒丈丆(string 丕专下丌丟不丐丕丏) { }

	private void 万专丏丏丐丘丟与且(bool 下丛丏丏丕世丗万专) { }

	private void 丈七丌上丞万万下丅() { }

	[IteratorStateMachine(typeof(与丄丒丅丟丘丝丞丌))]
	private IEnumerator 丈上丅丅丆丂丛丐丞() { }

	private void 三不丅丛下上下丕丆(List<丝丈三七丈上一上丂> 与丗丕丟丒世不与三) { }

	private void 三丘业丅万丞丏丛丝(string 且丄丐丄丒丌东丙万) { }

	private void 下丄三万七与专丑丘(string 且丄丐丄丒丌东丙万) { }

	private void 下丟丄丄与丗丕丞丆() { }

	private void 丌丛专丂一业七丐丗() { }

	internal void 丌丝专业万丘丏丗世() { }

	private void 丌丞一丟三丐不丐东(UILabel 下丈丒世丐上且丄丙) { }

	private void 不丘丟丏丙丅丟丆丕() { }

	private void 不丙上且丝丙东世一() { }

	private void 与上丂业东丞世丏丞() { }

	private void 与丛三下丐丗专丟丟(int 丒丟专丞丆丏与下业, string 下与丟丙且丕与专丒) { }

	private void 丏一丘丟万上丐丙下(List<丝丈三七丈上一上丂> 与丗丕丟丒世不与三) { }

	private void 丐一丈业不丂与不专(string 且丄丐丄丒丌东丙万) { }

	[CompilerGenerated]
	internal static ClanStartGui_v2 丑下与丕一丈丅丁丛() { }

	internal void 丒且与丟丟丕业丏丙(bool 丒丅丛丂世丑丏不下) { }

	private void 丒东丄丆丄上丞丐丌(int 丏业万丙丝丕丈丙下, int 与丒丘一丌不万万丘) { }

	private void 专三丆丒专丕丄上丈() { }

	private bool 丗七业丞丛业丑一丝() { }

	[CompilerGenerated]
	private static void 丗丕丑丞丒世丁丕三(ClanStartGui_v2 丞丟丟上七丗不下丐) { }

	private void 且不且上且丅丁东丛() { }

	private void 且业万不一丏丏专东(bool 丞丟丟上七丗不下丐) { }

	private void 世上一上专丂下丏丟(string 且丄丐丄丒丌东丙万) { }

	private void 丙丆丒东丑世丟丄世(丟上专七丁上丆丄丘 且丄丐丄丒丌东丙万) { }

	private void 丙丛业丅丕丒丏丑丅() { }

	private void 业下七丏丘丑丌丄世() { }

	private void 业不丆丌丒世业三丂(string 丏丑丙丈丐丄丗不且) { }

	private void 业专万丄丄丈七万丙(丒丈七丄下专丗丁一 丌一上丂东丏丈丛丏) { }

	private void 东上丒丁丆丌丅上且(丘丏丈丟丕丕丂一专 丂丝丝丒丁丐丙丑业) { }

	private void 东且丙丅上丏丗东万(丒丈七丄下专丗丁一 丌一上丂东丏丈丛丏) { }

	private void 丝七丟且丝与丒丘丙() { }

	[IteratorStateMachine(typeof(丁丂丑丙下丒上东丝))]
	private IEnumerator 丝丗专丛丘业东专丙(CancellationToken 丙三丏与丞三三东丌) { }

	private void 丝丛万丛一丝丞万七(UILabel 下丈丒世丐上且丄丙, string 三上上丒东丘丝一丅) { }

	private void 丞与七丒丒下丆丈一() { }

}
