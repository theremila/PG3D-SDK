namespace RilisoftBot;

internal class CubeBossAnimationController : MonoBehaviour
{
	internal class CubeBossSide
	{
		public 七丝与丛丞专丈丌万 cubeColor; //Field offset: 0x10
		public BaseBot botLogic; //Field offset: 0x18

		public CubeBossSide() { }

	}

	public enum 七丝与丛丞专丈丌万 : int
	{
		none = 0,
		red = 1,
		blue = 2,
		green = 3,
		yellow = 4,
	}

	[CompilerGenerated]
	private sealed class 丅业丞丙丁丐丁丆丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CubeBossAnimationController <>4__this; //Field offset: 0x20
		public 七丝与丛丞专丈丌万 chooseColor; //Field offset: 0x28
		private bool <speedAnimate>5__2; //Field offset: 0x2C
		private string <chooseColorString>5__3; //Field offset: 0x30
		private string <colorString>5__4; //Field offset: 0x38
		private string <animString>5__5; //Field offset: 0x40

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
		public 丅业丞丙丁丐丁丆丑(int <>1__state) { }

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

	private 七丝与丛丞专丈丌万 下丕丘丞丌专专丕丕; //Field offset: 0x20
	public BotAiController controller; //Field offset: 0x28
	public SwitchLogicBaseBot baseLogic; //Field offset: 0x30
	public Animation animation; //Field offset: 0x38
	private 七丝与丛丞专丈丌万 专且世与业七上丐丛; //Field offset: 0x40
	private float 丏一丒上丛丝丏三丌; //Field offset: 0x44
	public List<CubeBossSide> listBossSide; //Field offset: 0x48

	public CubeBossAnimationController() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal void 丕专七下丗且丙业世() { }

	internal void 丛与丘下丗丘丁下丙(BaseBot 上丘世专丒丑丝丑七) { }

	internal void 丛与丘下丗丘丁下丙(七丝与丛丞专丈丌万 七不世丄业丆业丒丏) { }

	private void 丛丙七丛下丅丛丁丈() { }

	[IteratorStateMachine(typeof(丅业丞丙丁丐丁丆丑))]
	internal IEnumerator 丛丙七丛下丅丛丁丈(七丝与丛丞专丈丌万 专且世与业七上丐丛) { }

}
