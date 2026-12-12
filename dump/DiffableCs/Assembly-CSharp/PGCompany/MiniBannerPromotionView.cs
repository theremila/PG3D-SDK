namespace PGCompany;

internal sealed class MiniBannerPromotionView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 上丌丛世一丏丛丁不 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 上丌丛世一丏丛丁不(int <>1__state) { }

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
	private StorePromotionConfig 丑丂丑与丕万且丛丙; //Field offset: 0x90
	private 丛世与丌专丌三且丘 不丌三上丞万丄丆丒; //Field offset: 0x98
	private OfferModule 且业丆丞世七丐丌丕; //Field offset: 0xA0
	private Color 一丟万三上专万业不; //Field offset: 0xA4
	private string 东业丄三丑丅下三丏; //Field offset: 0xB8
	private Texture 丆丅不与丐丑上三丞; //Field offset: 0xC0
	private bool 丌三丄丘七丞丏业丝; //Field offset: 0xC8
	private Coroutine 丝丕世丗丘下丙业世; //Field offset: 0xD0

	public MiniBannerPromotionView() { }

	private void OnDestroy() { }

	private void Start() { }

	internal bool 丒丁万丄与丕一专丆(BonusData 上丗丝万七丅丏万且) { }

	[IteratorStateMachine(typeof(上丌丛世一丏丛丁不))]
	private IEnumerator 专丈与丗丅三丄丈丘() { }

}
