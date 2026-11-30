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

		internal Transform 丟丒丈丞丒丕丅七且(ButtonJoystickAdjust j) { }

	}

	[CompilerGenerated]
	private sealed class 东丌七丕丝丝专丄丞 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 东丌七丕丝丝专丄丞(int <>1__state) { }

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
	private DeviceOrientation 丗专丐丝不丄世七丛; //Field offset: 0x30
	private bool 东丌上丑东世一一专; //Field offset: 0x34
	private bool 丗丌一丈丈丘丞丟丂; //Field offset: 0x35

	public iPhoneXOrientationDetector() { }

	public void Init() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetCoordForSave() { }

	private DeviceOrientation 丏丞丁丛上丄业万丞() { }

	[IteratorStateMachine(typeof(东丌七丕丝丝专丄丞))]
	private IEnumerator 丘丌七丌丑且三丅丛() { }

	private void 丘丏下下万丘上丝不(DeviceOrientation 且丄丐丄丒丌东丙万) { }

}
