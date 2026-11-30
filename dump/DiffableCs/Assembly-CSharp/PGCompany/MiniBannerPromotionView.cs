namespace PGCompany;

internal sealed class MiniBannerPromotionView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丒丛丞丆丞丅丒且且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MiniBannerPromotionView <>4__this; //Field offset: 0x20
		private float <blockShowTime>5__2; //Field offset: 0x28
		private float <hideShowTime>5__3; //Field offset: 0x2C
		private float <contentChangeTimeLeft>5__4; //Field offset: 0x30
		private int <changeCounter>5__5; //Field offset: 0x34
		private UIWidget <currentContainer>5__6; //Field offset: 0x38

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
		public 丒丛丞丆丞丅丒且且(int <>1__state) { }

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

	[SerializeField]
	private UILabel _header; //Field offset: 0x50
	[SerializeField]
	private TimerUI _timer; //Field offset: 0x58
	[SerializeField]
	private GameObject _timerContainer; //Field offset: 0x60
	[SerializeField]
	private GameObject _presentationContainer; //Field offset: 0x68
	[SerializeField]
	private UIWidget _oneItemContainer; //Field offset: 0x70
	[SerializeField]
	private UIWidget _twoItemsContainer; //Field offset: 0x78
	[SerializeField]
	private UIBasicSprite _bgSprite; //Field offset: 0x80
	[SerializeField]
	private UIBasicSprite _bgPattern; //Field offset: 0x88
	private StorePromotionConfig 业丟与丂丘与丂世丐; //Field offset: 0x90
	private 三丙东丛丐丁世丒万 丄丝丛丒丞丕东东丗; //Field offset: 0x98
	private OfferModule 丘丒专世东且丞一不; //Field offset: 0xA0
	private Color 丗丂丆丙下三丒世东; //Field offset: 0xA4
	private string 丛丘丂丄丙丟且丐丟; //Field offset: 0xB8
	private Texture 东下丒万且丒一丗一; //Field offset: 0xC0
	private bool 丂上下丗万东丗上丑; //Field offset: 0xC8
	private Coroutine 丑丁丂丑丕七丙专不; //Field offset: 0xD0

	public MiniBannerPromotionView() { }

	private void OnDestroy() { }

	private void Start() { }

	internal bool 三丄丕丟丕三业丞丝(BonusData 丗不专下丒丗丞丝丄) { }

	[IteratorStateMachine(typeof(丒丛丞丆丞丅丒且且))]
	private IEnumerator 丞丒丂丛七世丆丏东() { }

}
