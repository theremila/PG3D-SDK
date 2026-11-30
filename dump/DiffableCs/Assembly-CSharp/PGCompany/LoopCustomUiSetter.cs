namespace PGCompany;

public class LoopCustomUiSetter : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丆下丛业丐业东丑丐
	{
		public LoopCustomUiSetter <>4__this; //Field offset: 0x10
		public string itemId; //Field offset: 0x18
		public int itemIndex; //Field offset: 0x20
		public CategoryNames category; //Field offset: 0x24
		public GameplayLoopType loopType; //Field offset: 0x28
		public bool showTimer; //Field offset: 0x2C
		public Action callbackByEnd; //Field offset: 0x30

		public 丆下丛业丐业东丑丐() { }

		internal void 一丂丐丝业丛业丄丁(GameObject prefab) { }

		internal void 世丐丘一七一丌丛丟(GameObject prefab) { }

	}

	public enum 上丈七丐丂丈丘下丁 : int
	{
		Now = 0,
		Start = 1,
		Wait = 2,
	}

	[CompilerGenerated]
	private sealed class 丛丅丝丕丒丏下丝丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string path; //Field offset: 0x20
		public string defaultPath; //Field offset: 0x28
		public LoopCustomUiSetter <>4__this; //Field offset: 0x30
		public string prefabName; //Field offset: 0x38
		private IEnumerator<专丒丂丝业丅丐丝丟> <request>5__2; //Field offset: 0x40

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
		public 丛丅丝丕丒丏下丝丗(int <>1__state) { }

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
	private string _prefabsPrefix; //Field offset: 0x20
	[SerializeField]
	private string _lkeyTimer; //Field offset: 0x28
	private GameObject 下丅丏丈丄七世业三; //Field offset: 0x30
	private string 与丅万丏丒丛万且丞; //Field offset: 0x38
	private Action<GameObject> 丗丕七丒丈丕丞三丛; //Field offset: 0x40

	public LoopCustomUiSetter() { }

	internal static 上丈七丐丂丈丘下丁 丂丂丟丞丏丑不丁丞(bool 且业业丙丆不丒丗不, string 与丗三丟丙世丕不三, string 丟丅上丕丟丌世丛丐) { }

	[IteratorStateMachine(typeof(丛丅丝丕丒丏下丝丗))]
	private IEnumerator 丅丝丝丆丂丆丂丌丙(string 丟丅上丕丟丌世丛丐, string 丄上业丆丑七且丞不, string 丂丁丐丁世丗上一专) { }

	private void 下业丈丆丂一与丈丈(GameObject 丐丗丟丌丌丘丐丅丄) { }

	private void 丑丅三丅三上丟丅下(string 丟东不万上不丌丆且, int 万丅三且丏丗丘业与, CategoryNames 丛丄丏丛丟丐不丞丐, GameplayLoopType 三世七丅下丁专丘且, bool 丏下丗丆丐丈不与丁, Action 丟专丅丝丏且上东丒) { }

	internal void 丙一丈丞上万丑业丝(string 丟东不万上不丌丆且, int 万丅三且丏丗丘业与, CategoryNames 丛丄丏丛丟丐不丞丐, GameplayLoopType 三世七丅下丁专丘且, bool 丏下丗丆丐丈不与丁, Action 丟专丅丝丏且上东丒 = null) { }

	private void 东丛丛丌专一丞丞一(GameObject 丐丗丟丌丌丘丐丅丄, string 丟东不万上不丌丆且, int 万丅三且丏丗丘业与, CategoryNames 丛丄丏丛丟丐不丞丐, GameplayLoopType 三世七丅下丁专丘且, bool 丏下丗丆丐丈不与丁, Action 丟专丅丝丏且上东丒) { }

}
