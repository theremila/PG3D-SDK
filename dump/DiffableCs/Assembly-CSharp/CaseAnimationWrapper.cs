//Type is in global namespace

public class CaseAnimationWrapper : MonoBehaviour
{
	internal struct 七丙东世丒丒上下东
	{
		public 专丑业丆三专丄丂丂 丈七一丙丕丄丛丅万; //Field offset: 0x0
		public 专丑业丆三专丄丂丂 丄丕丒丄世三丑一一; //Field offset: 0x4
		public 丈丄丄世丁世丒丐不 专丂丁丞丙世丘丈三; //Field offset: 0x8
		public bool 丝丝丘业东七东一丑; //Field offset: 0xC

		public 七丙东世丒丒上下东(专丑业丆三专丄丂丂 丈七一丙丕丄丛丅万, 专丑业丆三专丄丂丂 丄丕丒丄世三丑一一, 丈丄丄世丁世丒丐不 专丂丁丞丙世丘丈三, bool 丝丝丘业东七东一丑) { }

	}

	internal enum 丈丄丄世丁世丒丐不 : int
	{
		accept = 0,
		bet = 1,
		betRise = 2,
		change = 3,
	}

	[CompilerGenerated]
	private sealed class 且业丒三世业丆丈业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CaseAnimationWrapper <>4__this; //Field offset: 0x20
		public 丈丄丄世丁世丒丐不 type; //Field offset: 0x28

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
		public 且业丒三世业丆丈业(int <>1__state) { }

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

	public Animator animPrev; //Field offset: 0x20
	public Animator animNext; //Field offset: 0x28
	public Transform casePrev; //Field offset: 0x30
	public Transform caseNext; //Field offset: 0x38
	public GameObject ParticleAccept; //Field offset: 0x40
	public GameObject ParticleRise; //Field offset: 0x48
	private GameObject[] 丗丄东与丝世专丙丟; //Field offset: 0x50
	private GameObject 丒丆丐东三且丒丏东; //Field offset: 0x58
	private GameObject 七且丝三业下下丐丛; //Field offset: 0x60
	private float 专不丆业丘世万且丆; //Field offset: 0x68
	private List<七丙东世丒丒上下东> 丆丈上万不丙丏专丘; //Field offset: 0x70
	private string 丙丂丝上丅且丈丒丙; //Field offset: 0x78

	public CaseAnimationWrapper() { }

	public void AddCaseAnimation(专丑业丆三专丄丂丂 丈七一丙丕丄丛丅万, 专丑业丆三专丄丂丂 丄丕丒丄世三丑一一, 丈丄丄世丁世丒丐不 专丂丁丞丙世丘丈三, bool 丝丝丘业东七东一丑) { }

	public void ClearAnimations() { }

	public void Initialize(string 丙丂丝上丅且丈丒丙) { }

	public void ResetState() { }

	private void Update() { }

	[IteratorStateMachine(typeof(且业丒三世业丆丈业))]
	private IEnumerator 下丞丄与丐与丝丄丗(丈丄丄世丁世丒丐不 丐丄丈业丆七丆不丕) { }

	private void 丙丐专丑丟丌丙丈丐(string 与丑一一且上丆丙丏) { }

	private void 丞丒上三丄丗一丅丂(七丙东世丒丒上下东 专丂丁丞丙世丘丈三) { }

	private GameObject 丞丘专专不丝丒丗万(专丑业丆三专丄丂丂 万丑丏一丟且丄丁丕) { }

}
