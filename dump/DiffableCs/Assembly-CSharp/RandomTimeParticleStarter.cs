//Type is in global namespace

public class RandomTimeParticleStarter : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丛三丒丐丗一与丝丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RandomTimeParticleStarter <>4__this; //Field offset: 0x20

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
		public 丛三丒丐丗一与丝丈(int <>1__state) { }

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

	internal enum 丞丙丗下且丅丐丒且 : int
	{
		PauseCurrentState = 0,
		ResetToFirstFrame = 1,
		StopAtSpecificFrame = 2,
	}

	public ParticleSystem particleSystemToControl; //Field offset: 0x20
	[Header("Delay before starting (range in seconds)")]
	public float startDelayMin; //Field offset: 0x28
	public float startDelayMax; //Field offset: 0x2C
	[Header("Delay before stopping (range in seconds)")]
	public float stopDelayMin; //Field offset: 0x30
	public float stopDelayMax; //Field offset: 0x34
	[Header("Stop options")]
	public 丞丙丗下且丅丐丒且 stopMode; //Field offset: 0x38
	[Header("Stop at Specific Frame (used if StopMode is StopAtSpecificFrame)")]
	[Tooltip("Frame number (starts from 1) to stop the animation")]
	public int targetFrame; //Field offset: 0x3C
	[Tooltip("Total number of frames in Texture Sheet Animation")]
	public int totalAnimationFrames; //Field offset: 0x40
	[Header("Loop Options")]
	[SerializeField]
	[Tooltip("If true - loop the random start-stop process; if false - stop after one iteration")]
	private bool useLoop; //Field offset: 0x44

	public RandomTimeParticleStarter() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丛三丒丐丗一与丝丈))]
	private IEnumerator 东丕三丗丐万世丆七() { }

}
