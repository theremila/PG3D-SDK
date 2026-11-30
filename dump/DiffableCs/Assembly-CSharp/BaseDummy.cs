//Type is in global namespace

public class BaseDummy : MonoBehaviour
{
	internal enum 不丞下三丙三丝丁丅 : int
	{
		AverageOnTier = 0,
		LowestOnTier = 1,
		HighestOnTier = 2,
	}

	internal enum 丐下丟世与丆丆业丏 : int
	{
		None = 0,
		LowArmorOnTier = 1,
		TopArmorOnTier = 2,
	}

	[CompilerGenerated]
	private sealed class 丗世丕丄丌下世丄丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseDummy <>4__this; //Field offset: 0x20
		public bool poison; //Field offset: 0x28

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
		public 丗世丕丄丌下世丄丂(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 且丙丂丗丑下丈丞丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseDummy <>4__this; //Field offset: 0x20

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
		public 且丙丂丗丑下丈丞丘(int <>1__state) { }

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

	public float health; //Field offset: 0x20
	private float 丞丘丘丄一丂丞丟不; //Field offset: 0x24
	public float awakeTime; //Field offset: 0x28
	public float hideTime; //Field offset: 0x2C
	private bool 丆世丆丒不丟丝不丌; //Field offset: 0x30
	private bool 丅丞丘与丏世专业丝; //Field offset: 0x31
	public bool flyTarget; //Field offset: 0x32
	public bool hidingTarget; //Field offset: 0x33
	private Animation 丒世上丈下不一万丘; //Field offset: 0x38
	private AudioSource 业丗东丂丁丂丙一丂; //Field offset: 0x40
	private float 丕丅且东丅丐丈一专; //Field offset: 0x48
	private float 丘丞东丗不七丕丟丞; //Field offset: 0x4C
	public Collider[] colliders; //Field offset: 0x50
	public Transform armorArmLeft; //Field offset: 0x58
	public Transform armorArmRight; //Field offset: 0x60
	public Transform armorPoint; //Field offset: 0x68
	public 不丞下三丙三丝丁丅 healthType; //Field offset: 0x70
	public 丐下丟世与丆丆业丏 armorType; //Field offset: 0x74
	public SkinnedMeshRenderer skinnedMesh; //Field offset: 0x78
	public Texture hitTexture; //Field offset: 0x80
	private Texture 丘丘丒丏专丒不丁丐; //Field offset: 0x88
	private Material 丐世丆丟丅且丌丅业; //Field offset: 0x90
	public AudioClip hitSound; //Field offset: 0x98
	public AudioClip upSound; //Field offset: 0xA0
	public AudioClip downSound; //Field offset: 0xA8
	public Transform jetpackPoint; //Field offset: 0xB0
	public GameObject jetpackSounds; //Field offset: 0xB8
	public Transform explosionEffect; //Field offset: 0xC0

	public bool 丁丐与东不丞丈丂东
	{
		 get { } //Length: 5
	}

	public BaseDummy() { }

	private void Awake() { }

	public bool get_isDead() { }

	private void OnDestroy() { }

	public void SetArmor(string 三丟三丛业丈丅专世) { }

	public void SetTextureForBody(Texture 丅东不丄与丕丗一丌) { }

	private void Start() { }

	private void Update() { }

	private void 丄丐丂丞且且丁丑万() { }

	private void 三丛丂上不不与丄丒() { }

	private void 下三丒下不三丟七丑() { }

	private void 不三不丁丝一上丞专(int 业丒丁一丗上丑丛与) { }

	private void 与丘丄丒世丑业丁业() { }

	[IteratorStateMachine(typeof(丗世丕丄丌下世丄丂))]
	private IEnumerator 丑丈丛丝丞世丙上丙(bool 丒丑专丂业丏下丏丂) { }

	[IteratorStateMachine(typeof(且丙丂丗丑下丈丞丘))]
	private IEnumerator 丗丆丐上丝东丙丑上() { }

	internal void 东丂东丗丟丝丈与专(float 丌丒下一丐丙丛七丄, 且业丏与七丘东丝丞 丌丕一万且上丈丅丑) { }

}
