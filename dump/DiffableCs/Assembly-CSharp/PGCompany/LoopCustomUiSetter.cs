namespace PGCompany;

public class LoopCustomUiSetter : MonoBehaviour
{
	public enum 丆上丑丏丏丘万丏上 : int
	{
		Now = 0,
		Start = 1,
		Wait = 2,
	}

	[CompilerGenerated]
	private sealed class 丝丗丛世丆不三丛东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string path; //Field offset: 0x20
		public string defaultPath; //Field offset: 0x28
		public LoopCustomUiSetter <>4__this; //Field offset: 0x30
		public string prefabName; //Field offset: 0x38
		private IEnumerator<丙丛七丙丛丒且丁且> <request>5__2; //Field offset: 0x40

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
		public 丝丗丛世丆不三丛东(int <>1__state) { }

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
	private sealed class 丞丟且丑与丂丐丈丅
	{
		public LoopCustomUiSetter <>4__this; //Field offset: 0x10
		public string itemId; //Field offset: 0x18
		public int itemIndex; //Field offset: 0x20
		public CategoryNames category; //Field offset: 0x24
		public GameplayLoopType loopType; //Field offset: 0x28
		public bool showTimer; //Field offset: 0x2C
		public Action callbackByEnd; //Field offset: 0x30

		public 丞丟且丑与丂丐丈丅() { }

		internal void 丁专七上丛不上丌万(GameObject prefab) { }

		internal void 与丗且丆东丈丏下三(GameObject prefab) { }

	}

	[SerializeField]
	private string _prefabsPrefix; //Field offset: 0x20
	[SerializeField]
	private string _lkeyTimer; //Field offset: 0x28
	private GameObject 丐丏丟丂万丆七丕丅; //Field offset: 0x30
	private string 三下丌与丑丝丒丆丟; //Field offset: 0x38
	private Action<GameObject> 丛与一不业专且丈丙; //Field offset: 0x40

	public LoopCustomUiSetter() { }

	[IteratorStateMachine(typeof(丝丗丛世丆不三丛东))]
	private IEnumerator 丂业丆丂丟丈丈世下(string 丈专丘丄丈丛东丛丞, string 丟丆丙丁丗上丄东丆, string 专丈不丕丗丁一丄丌) { }

	private void 万业丕丘三万丘丈丞(string 丂不七丄世万丁丆世, int 世丂东上一三丈与不, CategoryNames 丗一专丁不丘下丞东, GameplayLoopType 世丛丙丆丙三且业丙, bool 丒丝丄丈丞上丄丙丁, Action 且与七丞丄世丌丕丕) { }

	private void 丈丁丟丗丛世三与世(GameObject 丄业丑业丂丕下丈与, string 丂不七丄世万丁丆世, int 世丂东上一三丈与不, CategoryNames 丗一专丁不丘下丞东, GameplayLoopType 世丛丙丆丙三且业丙, bool 丒丝丄丈丞上丄丙丁, Action 且与七丞丄世丌丕丕) { }

	internal static 丆上丑丏丏丘万丏上 上业丅丑丝丛丒丏丏(bool 丕丟丈七丑丝丆丆七, string 丁丕专业丄丘丕上万, string 丈专丘丄丈丛东丛丞) { }

	internal void 世丅专与且万丌丗七(string 丂不七丄世万丁丆世, int 世丂东上一三丈与不, CategoryNames 丗一专丁不丘下丞东, GameplayLoopType 世丛丙丆丙三且业丙, bool 丒丝丄丈丞上丄丙丁, Action 且与七丞丄世丌丕丕 = null) { }

	private void 丙丟一丈丄一丒上不(GameObject 丄业丑业丂丕下丈与) { }

}
