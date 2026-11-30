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

		internal void 万丅一一丞业丑丁丗(EventButton bt) { }

	}

	[CompilerGenerated]
	private sealed class 丂一一丄上丌一东丟 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丂一一丄上丌一东丟(int <>1__state) { }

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
	private sealed class 万丒丆万丈丅一下丑
	{
		public 丏丒专下东丂丟丗丄 eventType; //Field offset: 0x10

		public 万丒丆万丈丅一下丑() { }

		internal bool 下丅丌丘丟不丝丒丂(EventButton x) { }

	}

	private EventHubBanner 世专丐七丛业丟丁丗; //Field offset: 0x50
	private 且三上且专丝丄丐万 丕业业丝丝丏丆东丄; //Field offset: 0x58
	private TimeSpan 上万丂丟世万丅且丝; //Field offset: 0x60
	private bool 丛丐丅丟丑上专丟专; //Field offset: 0x68
	private List<丆东丛万七一丗与七> 上一业丑七丁丟不业; //Field offset: 0x70
	private readonly HashSet<丏丒专下东丂丟丗丄> 丈丒丏丁丄三丝上上; //Field offset: 0x78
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
	private 丕丝丙七且丝丐业一 丅不一丛专下丐丆万; //Field offset: 0xE8
	[CompilerGenerated]
	private 丏丒专下东丂丟丗丄 <下七丙丄丂丙丄丏业>k__BackingField; //Field offset: 0xF0

	internal EventHubBanner 万专丛且丘丄丑一丏
	{
		internal get { } //Length: 5
	}

	internal 丏丒专下东丂丟丗丄 万世丂丗丑丙丛丏丑
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal 且世丄三丈世上不一 丛三丐丘丝丆丕丌不
	{
		internal get { } //Length: 225
	}

	public EventHubView() { }

	private void Awake() { }

	private void OnDestroy() { }

	public void SetBackground(Material 丌不七丐丗丌丛丙上) { }

	public void SetSubtitle(string 三上上丒东丘丝一丅) { }

	public void SetTimerUntilEventEnd(int 丏丄丂丅丒七丛丐丞) { }

	public void SetTitle(string 三上上丒东丘丝一丅) { }

	public void U_GoToEventClicked() { }

	public void U_ShowPresentation() { }

	private void Update() { }

	private void 一丁丛专丞丟丈丐丛() { }

	private void 丁丁丗丁丕丝丂丆七() { }

	internal EventHubBanner 丂且东专丈丝丄世三() { }

	private void 七丒丂不丒丒业世丄() { }

	[CompilerGenerated]
	internal 丏丒专下东丂丟丗丄 丆丞丗丑丗上丐丘丈() { }

	private void 丈丁与东丏丅丟七丒() { }

	private void 丈丆东丌丂丅万东丟() { }

	internal void 三丌丅丐丆丟下丅下(丏丒专下东丂丟丗丄 专万丁丌且丌万丟丘) { }

	private void 上专世丕丄专且丌丄(bool 与丒业上下丆丏东七 = false) { }

	[CompilerGenerated]
	private void 丌专丒七三丈丒丝丘(丏丒专下东丂丟丗丄 丞丟丟上七丗不下丐) { }

	internal void 不丐丅一丝丞丝业丅(丕丙丏丏下丘不丝丆 且丂丆上丞丒万丂丂) { }

	internal void 不丐丅一丝丞丝业丅(丑万丌丟七丙丈丕万 世世丈下丆丟丆业下) { }

	internal void 不丐丅一丝丞丝业丅(专丟专不丏丘丛三万 丝丂东下丕不业丙丕) { }

	internal void 不丐丅一丝丞丝业丅(List<丂七丙丟丛东丄丑丑> 丌丆东丒万丝业丛丘) { }

	private void 与丌丛丒丒专万丟丝() { }

	internal void 与丒专丕丛丏丗丞上(bool 下丛万丄丈一丗丘丕) { }

	[IteratorStateMachine(typeof(丂一一丄上丌一东丟))]
	private IEnumerator 丏专丘丄丂业丕丞七() { }

	internal void 专下丐丈丅且丆与丅(List<丆东丛万七一丗与七> 不不丏业丒万专上一) { }

	internal void 专丙丌业万丑丐丑七() { }

	internal void 丗丂丂不丞丕业丟丒(bool 下丛万丄丈一丗丘丕) { }

	private void 丗不一丁七丅丝丄万() { }

	private void 丕丘七丅丄丒丗丕丑() { }

	internal void 丙一丈丞上万丑业丝(EventHubBanner 丌丅万万与专丌丝丗, 且三上且专丝丄丐万 丌丏与丂不丘专不丛) { }

	private 丏丒专下东丂丟丗丄 丙丆丛且专不丗丄丆() { }

	internal void 业丅业丌七丞丑丛丁(丏丒专下东丂丟丗丄 丏且丟一丞丁丙丗与) { }

	private string 业丒丒丘丝丕业丙丒(TimeSpan 丁丙业丑丟丟一丛与) { }

	private void 丛丕丕东丆业丝且东() { }

	private void 丝世业七丕丛万丐一() { }

	internal 且世丄三丈世上不一 丟丄一丕一丂丘一丕() { }

}
