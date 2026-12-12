//Type is in global namespace

public class FlashFire : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丈丆丄丞万与万丒丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FlashFire <>4__this; //Field offset: 0x20
		public Player_move_c moveC; //Field offset: 0x28
		private Ray <ray>5__2; //Field offset: 0x30
		private bool <isReflection>5__3; //Field offset: 0x48
		private int <_countReflection>5__4; //Field offset: 0x4C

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
		public 丈丆丄丞万与万丒丂(int <>1__state) { }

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

	public GameObject gunFlashObj; //Field offset: 0x20
	public float timeFireAction; //Field offset: 0x28
	private float 丑丗万丐丂丙丑丁一; //Field offset: 0x2C
	public WeaponSounds ws; //Field offset: 0x30

	public FlashFire() { }

	private void OnDisable() { }

	private void Start() { }

	public void StartGunFlash() { }

	public void StartGunFlashDelayed(float 丘丗丙上且三丒丏丛) { }

	public void StopGunFlash(bool 丅万丁丁一不东丌丄 = false) { }

	private void Update() { }

	internal void 丏丗丒万与三丑下丘(Player_move_c 丈上丟丁丟上东下丒) { }

	[IteratorStateMachine(typeof(丈丆丄丞万与万丒丂))]
	internal IEnumerator 丙东专一世丛丙七丆(Player_move_c 丈上丟丁丟上东下丒) { }

}
