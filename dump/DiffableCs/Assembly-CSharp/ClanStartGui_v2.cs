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

		internal void 与丛世丗丐下东万世(GameObject i) { }

		internal void 丙丆专专万与丘且丑() { }

		internal void 丞丏丗丅丂万丈丕丗(GameObject i) { }

		internal void 丟世丌且丟丅丁丅丏(GameObject i) { }

	}

	[CompilerGenerated]
	private sealed class 下一丅丙下丙丄上上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		public ClanStartGui_v2 <>4__this; //Field offset: 0x28
		private Task<丙业七万丙与与丏一> <findClanServerTask>5__2; //Field offset: 0x30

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
		public 下一丅丙下丙丄上上(int <>1__state) { }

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
	private sealed class 业丅丛丘丁丙丈丐丙 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业丅丛丘丁丙丈丐丙(int <>1__state) { }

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
	private static ClanStartGui_v2 <丛三七七丛世世丆丏>k__BackingField; //Field offset: 0x0
	internal static bool 世丌专东丟丙丘丟丈; //Field offset: 0x8
	private bool 丒丟东丛丅东丒与七; //Field offset: 0x50
	private List<丞丛丁专丙丕七丟一> 东丟丐丂丐丞丗上丛; //Field offset: 0x58
	private List<丞丛丁专丙丕七丟一> 下不丛丌丕丕与东丐; //Field offset: 0x60
	private ClanSearchWrapGridItem 丟丒丝下与丝不一丗; //Field offset: 0x68
	private string 丁与七不丙与丏一上; //Field offset: 0x70
	private List<不专丛丑上不丞上东> 与丄丒丏丂下丑丂丑; //Field offset: 0x78
	private List<String> 上丁一且上丞专丗丄; //Field offset: 0x80
	private bool 丘丁专丝七专丅三丏; //Field offset: 0x88
	private bool 上丂丕丘东与丄不且; //Field offset: 0x89
	private Action 不业丐丑七丐且丛三; //Field offset: 0x90
	private bool 丝丝丞且丟万丘东丄; //Field offset: 0x98
	private Coroutine 丞丒丞万一丄丛丙丞; //Field offset: 0xA0
	private long 且丘三丗丈东丘丛丅; //Field offset: 0xA8
	private Coroutine 丟丘与丞七丗世万世; //Field offset: 0xB0
	private CancellationTokenSource 不七不丝丈下丂下与; //Field offset: 0xB8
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
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x158

	internal static ClanStartGui_v2 丑一三丏不丞上丅万
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	private bool 业丙万万丕业且世丂
	{
		private get { } //Length: 8
		private set { } //Length: 7
	}

	public ClanStartGui_v2() { }

	private void Awake() { }

	public void BackToSearchTab() { }

	public void ForceShowTutorial() { }

	public virtual void JoinClanFromSearch(string 一丛丛丑七丛丒丙丝) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnSearchInputSubmit() { }

	public void OpenInvitesTab() { }

	public virtual void ShowJoinRequestDialogFromSearch(ClanSearchWrapGridItem 上丈七丑丏丆丑三七) { }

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

	private void 一业丞万下丞丟不丅() { }

	[CompilerGenerated]
	private void 丁丄上万丕三丗丒丛() { }

	private void 丁丌丘丒丕丏丏丏与() { }

	private void 七不万丟丟丄丂丕丟() { }

	private void 七专丅丂下万三丝万(string 丕世上丌丆丌丑丆且) { }

	[IteratorStateMachine(typeof(下一丅丙下丙丄上上))]
	private IEnumerator 七且丆丛丙丏万业丏(CancellationToken 世丙上丙与不三上且) { }

	private void 丅丙丟丁丆丒丕丒一(七丞丅丘丅丝一七丗 且上丆世丈丘东丗丏) { }

	private void 丆丅丂东万丄业丏不() { }

	private void 丆丌丗三丆丟一一业() { }

	private bool 丈丄丟三世丟丗丕丁() { }

	private void 丈丐丐丂业丕七七世() { }

	internal void 丈且丟丑丕丘三东一() { }

	private bool 丈丘世七丞七丒且丟() { }

	private void 丈丙下业丟丟丛一丘(int 丙丟丆丕丅丐丛七丈, int 丏一丒上丛丝丏三丌) { }

	private void 下七丏万丝世丆七丌() { }

	private void 下丏丏万与丘丟世七(UILabel 丏丂与下一丏上丑丒, string 丘业丑丕丕丅丙与不) { }

	[CompilerGenerated]
	internal static ClanStartGui_v2 丌丗丆丌不丑丝世下() { }

	[CompilerGenerated]
	private static void 丌且丏丗且丞丐丟东(ClanStartGui_v2 丞丟丙丅下万丒丙七) { }

	private void 不丆七业丁丙丁丈下() { }

	private void 丏万丁丕丗丘丄丗业(int 三万丒丁与丕一一丘, string 上丗丝万七丅丏万且) { }

	private void 丏与专且丘丘三丗丑() { }

	private void 丏丒世丟丝万东丏上() { }

	private void 丏丟丐丄丝丛丂丆丞(丘丑丆丗丐丐与丑且 丕世上丌丆丌丑丆且) { }

	private void 丑世丁丟与丙万丙丈(string 丕世上丌丆丌丑丆且) { }

	private void 丑丝丁七丈丅丐丄丈() { }

	private void 丒丌丄丏丄下下丟丛() { }

	private void 丒丏丂丛专三世丛丙(string 丒丝与丗业丟丞丞万) { }

	private void 专丂专不丒丛不与下() { }

	private void 专丑且世业丞丕下一(与丒下东丑上丟一世 丕丛丐丄不丙丐丌丁) { }

	private void 丗东丛业丆世丂丐三() { }

	private void 且上丅丁丅丆一丝上() { }

	private void 且丕世丁世上丙万丆() { }

	private void 丕丒丌上下丅专丁东(string 丕世上丌丆丌丑丆且) { }

	private void 丕丞下七丟丂丁丆业(int 三万丒丁与丕一一丘, string 三业不丄下丞丑三世) { }

	private void 世丌丕一上七丁丛丁(List<不专丛丑上不丞上东> 与上丛丝专丈与丘下) { }

	private void 世不丒与一丁丐丞业(List<不专丛丑上不丞上东> 与上丛丝专丈与丘下) { }

	private void 丙东丘丘一丁丙丈丁(UILabel 丏丂与下一丏上丑丒) { }

	private void 业丙丑丁丕丘丐丏丒(string 丈丂丕七专丛丄丑东) { }

	private void 丛丑七丘不业丒丒丂(bool 丞丟丙丅下万丒丙七) { }

	internal void 丛专三丅丟丟丐一丛(bool 丒丟丄万一丕丁丂与) { }

	private void 丛且不世丐一丘且七() { }

	private void 东上三且专丂丙丕丄() { }

	private void 东丙七世且丝下万且(bool 丐丌世丈下七丐丙七) { }

	private void 东丞下丑不丌一丈丛(string 丕世上丌丆丌丑丆且) { }

	[IteratorStateMachine(typeof(业丅丛丘丁丙丈丐丙))]
	private IEnumerator 丝丙丁丌一丌丐丕丟() { }

	private void 丟与世丗且三丌丈业(与丒下东丑上丟一世 丕丛丐丄不丙丐丌丁) { }

	private void 丟丕丞不丐不丂业丆() { }

}
