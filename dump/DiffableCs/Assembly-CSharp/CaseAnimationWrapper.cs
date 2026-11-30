//Type is in global namespace

public class CaseAnimationWrapper : MonoBehaviour
{
	internal enum 三丐丘丂丄丟丞丙与 : int
	{
		accept = 0,
		bet = 1,
		betRise = 2,
		change = 3,
	}

	[CompilerGenerated]
	private sealed class 丐七一不万丘丐丟丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CaseAnimationWrapper <>4__this; //Field offset: 0x20
		public 三丐丘丂丄丟丞丙与 type; //Field offset: 0x28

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
		public 丐七一不万丘丐丟丈(int <>1__state) { }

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

	internal struct 丐三丆丕丆丅丙丙世
	{
		public 丗丄丝丝丄丒丂丆丆 丂一丂丂丏丟丐丏丌; //Field offset: 0x0
		public 丗丄丝丝丄丒丂丆丆 丝丟与丌丅丙下上丐; //Field offset: 0x4
		public 三丐丘丂丄丟丞丙与 丒三下万丌丈不丈丆; //Field offset: 0x8
		public bool 丙下丛丑丈丒丟丈丝; //Field offset: 0xC

		public 丐三丆丕丆丅丙丙世(丗丄丝丝丄丒丂丆丆 丂一丂丂丏丟丐丏丌, 丗丄丝丝丄丒丂丆丆 丝丟与丌丅丙下上丐, 三丐丘丂丄丟丞丙与 丒三下万丌丈不丈丆, bool 丙下丛丑丈丒丟丈丝) { }

	}

	public Animator animPrev; //Field offset: 0x20
	public Animator animNext; //Field offset: 0x28
	public Transform casePrev; //Field offset: 0x30
	public Transform caseNext; //Field offset: 0x38
	public GameObject ParticleAccept; //Field offset: 0x40
	public GameObject ParticleRise; //Field offset: 0x48
	private GameObject[] 丅丈丌专丄丆丗丅丆; //Field offset: 0x50
	private GameObject 丆丛丌七丕世丂丂丆; //Field offset: 0x58
	private GameObject 东业丆丌与丙丙七下; //Field offset: 0x60
	private float 上下上丟业丁专丑上; //Field offset: 0x68
	private List<丐三丆丕丆丅丙丙世> 丂丘专丛丒上三万上; //Field offset: 0x70
	private string 七不丕丏丈丟丑丅丘; //Field offset: 0x78

	public CaseAnimationWrapper() { }

	public void AddCaseAnimation(丗丄丝丝丄丒丂丆丆 丂一丂丂丏丟丐丏丌, 丗丄丝丝丄丒丂丆丆 丝丟与丌丅丙下上丐, 三丐丘丂丄丟丞丙与 丒三下万丌丈不丈丆, bool 丙下丛丑丈丒丟丈丝) { }

	public void ClearAnimations() { }

	public void Initialize(string 七不丕丏丈丟丑丅丘) { }

	public void ResetState() { }

	private void Update() { }

	private void 七丕丑与丕丘且一上(丐三丆丕丆丅丙丙世 丒三下万丌丈不丈丆) { }

	private void 丄丛丘丕丅且丑下丒(string 丆丘丒丂丌丂七丒丐) { }

	private GameObject 万丈专丘丆丌三丌东(丗丄丝丝丄丒丂丆丆 业上丝业万与且不丕) { }

	[IteratorStateMachine(typeof(丐七一不万丘丐丟丈))]
	private IEnumerator 不万业不且丟丈丐丒(三丐丘丂丄丟丞丙与 专万丁丌且丌万丟丘) { }

}
