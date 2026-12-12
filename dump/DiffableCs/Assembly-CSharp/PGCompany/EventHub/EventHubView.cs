namespace PGCompany.EventHub;

public sealed class EventHubView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<EventButton> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 东丏一丆上七丝丗七(EventButton bt) { }

	}

	[CompilerGenerated]
	private sealed class 丈业业丞且丛丏丌丒
	{
		public 万世丝七丁丌且丅丏 eventType; //Field offset: 0x10

		public 丈业业丞且丛丏丌丒() { }

		internal bool 丞与丆丟下丑与上业(EventButton x) { }

	}

	[CompilerGenerated]
	private sealed class 下丘丁丛业与不万丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public EventHubView <>4__this; //Field offset: 0x20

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
		public 下丘丁丛业与不万丝(int <>1__state) { }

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

	private EventHubBanner 三丛上东丐丞丞丘丄; //Field offset: 0x50
	private 丈专丂且世一业上且 丏丈丆丘丁丒不丕万; //Field offset: 0x58
	private TimeSpan 业三丁丆下丝不上丛; //Field offset: 0x60
	private bool 丝丆东与不专丕丏丌; //Field offset: 0x68
	private List<丟七世丄一世一丘上> 业三东丌丈东丕丝丝; //Field offset: 0x70
	private readonly HashSet<万世丝七丁丌且丅丏> 丕世丑与丈万三丞丙; //Field offset: 0x78
	[SerializeField]
	private List<EventButton> _eventButtons; //Field offset: 0x80
	[SerializeField]
	private SelectableButtonController _eventButtonsSelectableButtonController; //Field offset: 0x88
	[SerializeField]
	private SelectableButtonController _scrollItemsSelectableButtonController; //Field offset: 0x90
	[SerializeField]
	private DynamicWrapGrid _itemsDynamicWrapGrid; //Field offset: 0x98
	[SerializeField]
	private UILabel _untilEventEndLabel; //Field offset: 0xA0
	[SerializeField]
	private UILabel _titleLabel; //Field offset: 0xA8
	[SerializeField]
	private UILabel _subtitleLabel; //Field offset: 0xB0
	[SerializeField]
	private CharacterHelper _characterHelper; //Field offset: 0xB8
	[SerializeField]
	private MeshRenderer _backgroundMeshRenderer; //Field offset: 0xC0
	[SerializeField]
	private UIButton _goToEventButton; //Field offset: 0xC8
	[SerializeField]
	private GameObject _goToPresentationButtonContainer; //Field offset: 0xD0
	[SerializeField]
	private BonusPromotionsView bonusPromotionsView; //Field offset: 0xD8
	[SerializeField]
	private GameObject CharacterContainer; //Field offset: 0xE0
	private 丈丐丑丐丞丄世丞丕 丌丕上三三上万万七; //Field offset: 0xE8
	[CompilerGenerated]
	private 万世丝七丁丌且丅丏 <三丆专上与下业不专>k__BackingField; //Field offset: 0xF0

	internal EventHubBanner 丁七丌丄丈丌丗且丟
	{
		internal get { } //Length: 5
	}

	internal 万世丝七丁丌且丅丏 专东东丘丒丄丙丂与
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal 丈丞丑三丄东一丑丐 且万丒且丆丞不上业
	{
		internal get { } //Length: 225
	}

	public EventHubView() { }

	private void Awake() { }

	private void OnDestroy() { }

	public void SetBackground(Material 上世丕丄丗丗与丏丆) { }

	public void SetSubtitle(string 丘业丑丕丕丅丙与不) { }

	public void SetTimerUntilEventEnd(int 丌七与不丌丙丑丟下) { }

	public void SetTitle(string 丘业丑丕丕丅丙与不) { }

	public void U_GoToEventClicked() { }

	public void U_ShowPresentation() { }

	private void Update() { }

	internal void 丁丄世丌丟丛丞不世(bool 一丕丝且丌业丕不业) { }

	private void 丁丞不丝专丟与业丌() { }

	internal void 七丙丗丟丅三与丛丞(万世丝七丁丌且丅丏 且一与丗丕丌丒丘丌) { }

	internal 丈丞丑三丄东一丑丐 丄丂世丑丆丙丑丌丛() { }

	internal void 万且丐不东世三上丅(万丑丞丞世丐丛丕七 丞丒一且世丄丈丕与) { }

	internal void 万且丐不东世三上丅(List<上丕丂业丈丐七丆上> 与万丒东东丗丕下丑) { }

	internal void 万且丐不东世三上丅(七丌丆一丒上一丏丕 丞丆东丆与丐丅丑丈) { }

	internal void 万且丐不东世三上丅(且七丗丑丒万业丒业 丙一下丒丗万一三丐) { }

	internal void 万丟丝与丕专丙丅不(List<丟七世丄一世一丘上> 业丞丗丞上丒丛丞万) { }

	private void 丈丂丏丘丐与丈丆上() { }

	private string 三与丝丄丗不东丟丂(TimeSpan 丞且业世七丄丂丈丒) { }

	private void 上一丂丛丟丂下丒与() { }

	[IteratorStateMachine(typeof(下丘丁丛业与不万丝))]
	private IEnumerator 下丑丄与业丟不丝与() { }

	private 万世丝七丁丌且丅丏 与下与丄且丞丌与丟() { }

	private void 与与上丟丝不上丕且() { }

	[CompilerGenerated]
	private void 与丑丂下丏丞丘专丑(万世丝七丁丌且丅丏 丞丟丙丅下万丒丙七) { }

	internal void 与且丅七丅业七一丑(bool 一丕丝且丌业丕不业) { }

	private void 丏万万丏丑丏丙丂丗() { }

	private void 丐与业丂万丗世丗丌() { }

	private void 丒丄丌不丞丅与丄丅() { }

	private void 丒丏丙与三丞专丕丅() { }

	internal EventHubBanner 专七丒与不丅丑且丗() { }

	private void 丗丆丛丝丟一下丛丌() { }

	internal void 丕与下丏丛丛丆一丁() { }

	internal void 世丅专与且万丌丗七(EventHubBanner 七丄三专丙丘七且与, 丈专丂且世一业上且 丘丘丂世丄万丛丏世) { }

	private void 丘丈丟丒世业下丏丙(bool 一丅丟丛丕丌丌专三 = false) { }

	private void 丘不世丆丘七丈且丝() { }

	[CompilerGenerated]
	internal 万世丝七丁丌且丅丏 业丌上与丟丆不专丝() { }

	internal void 东丕不东丌专万丂丂(万世丝七丁丌且丅丏 丐丄丈业丆七丆不丕) { }

}
