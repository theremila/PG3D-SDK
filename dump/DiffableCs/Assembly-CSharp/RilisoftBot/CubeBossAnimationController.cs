namespace RilisoftBot;

internal class CubeBossAnimationController : MonoBehaviour
{
	internal class CubeBossSide
	{
		public 丏万丌下万东下三且 cubeColor; //Field offset: 0x10
		public BaseBot botLogic; //Field offset: 0x18

		public CubeBossSide() { }

	}

	public enum 丏万丌下万东下三且 : int
	{
		none = 0,
		red = 1,
		blue = 2,
		green = 3,
		yellow = 4,
	}

	[CompilerGenerated]
	private sealed class 丙丙下且丆丏丞不丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CubeBossAnimationController <>4__this; //Field offset: 0x20
		public 丏万丌下万东下三且 chooseColor; //Field offset: 0x28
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
		public 丙丙下且丆丏丞不丅(int <>1__state) { }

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

	private 丏万丌下万东下三且 上下丅世丈不丐丈丗; //Field offset: 0x20
	public BotAiController controller; //Field offset: 0x28
	public SwitchLogicBaseBot baseLogic; //Field offset: 0x30
	public Animation animation; //Field offset: 0x38
	private 丏万丌下万东下三且 东东世丕丟丗丟丕丐; //Field offset: 0x40
	private float 与丒丘一丌不万万丘; //Field offset: 0x44
	public List<CubeBossSide> listBossSide; //Field offset: 0x48

	public CubeBossAnimationController() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal void 丄一丒万与一丙下不(BaseBot 丗下丑丒丕丏一东丅) { }

	internal void 丄一丒万与一丙下不(丏万丌下万东下三且 丑丘丗与世三丘下丆) { }

	internal void 丘专丂丏万东丌丁且() { }

	private void 业与上丈丝丙丞丟丆() { }

	[IteratorStateMachine(typeof(丙丙下且丆丏丞不丅))]
	internal IEnumerator 业与上丈丝丙丞丟丆(丏万丌下万东下三且 东东世丕丟丗丟丕丐) { }

}
