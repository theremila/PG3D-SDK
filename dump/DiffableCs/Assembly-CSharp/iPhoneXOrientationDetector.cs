//Type is in global namespace

[RequireComponent(typeof(UIAnchor))]
public class iPhoneXOrientationDetector : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ButtonJoystickAdjust, Transform> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Transform 且与丞下万丗丘且丂(ButtonJoystickAdjust j) { }

	}

	[CompilerGenerated]
	private sealed class 万丘不万丒三丕丂万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public iPhoneXOrientationDetector <>4__this; //Field offset: 0x20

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
		public 万丘不万丒三丕丂万(int <>1__state) { }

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
	private UIAnchor anchor; //Field offset: 0x20
	[SerializeField]
	private Transform[] buttons; //Field offset: 0x28
	private DeviceOrientation 丛丈三上丟丌丘世丏; //Field offset: 0x30
	private bool 东七七丙世不丙丑丗; //Field offset: 0x34
	private bool 上丗丈丁丛丄丗丞丁; //Field offset: 0x35

	public iPhoneXOrientationDetector() { }

	public void Init() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetCoordForSave() { }

	[IteratorStateMachine(typeof(万丘不万丒三丕丂万))]
	private IEnumerator 与三丅上丙丂丂丝上() { }

	private void 丗丘丐丄与丞不与与(DeviceOrientation 丕世上丌丆丌丑丆且) { }

	private DeviceOrientation 且丒丐丕丑丏丗丆丕() { }

}
