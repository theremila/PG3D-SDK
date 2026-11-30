//Type is in global namespace

public class XsollaBrowserInput : XsollaBrowserBaseModule, IXsollaBrowserInput
{
	private class KeyboardClass : IXsollaBrowserKeyboardInput
	{
		private readonly IBrowserDriver driver; //Field offset: 0x10

		public KeyboardClass(IBrowserDriver driver) { }

		private override void IXsollaBrowserKeyboardInput.KeyDown(string key, Action<String> callback) { }

		private override void IXsollaBrowserKeyboardInput.KeyUp(string key, Action<String> callback) { }

		private override void IXsollaBrowserKeyboardInput.PressKey(string key, Action<String> callback) { }

	}

	private class MouseClass : IXsollaBrowserMouseInput
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public Action<Vector2> callback; //Field offset: 0x10

			public <>c__DisplayClass2_0() { }

			internal void <IXsollaBrowserMouseInput.Click>b__0(decimal _x, decimal _y) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public Action<Vector2> callback; //Field offset: 0x10

			public <>c__DisplayClass3_0() { }

			internal void <IXsollaBrowserMouseInput.MoveTo>b__0(decimal _x, decimal _y) { }

		}

		private readonly IBrowserDriver driver; //Field offset: 0x10

		public MouseClass(IBrowserDriver driver) { }

		private override void IXsollaBrowserMouseInput.Click(Vector2 coordinates, Action<Vector2> callback) { }

		private override void IXsollaBrowserMouseInput.MoveTo(Vector2 coordinates, Action<Vector2> callback) { }

	}

	private IXsollaBrowserMouseInput mouse; //Field offset: 0x40
	private IXsollaBrowserKeyboardInput keyboard; //Field offset: 0x48

	private override IXsollaBrowserKeyboardInput IXsollaBrowserInput.Keyboard
	{
		private get { } //Length: 136
	}

	private override IXsollaBrowserMouseInput IXsollaBrowserInput.Mouse
	{
		private get { } //Length: 136
	}

	public XsollaBrowserInput() { }

	private override IXsollaBrowserKeyboardInput IXsollaBrowserInput.get_Keyboard() { }

	private override IXsollaBrowserMouseInput IXsollaBrowserInput.get_Mouse() { }

}
