//Type is in global namespace

public sealed class AssetBundlesStateMonitorView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 下丒丐丛下丙与一丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AssetBundlesStateMonitorView <>4__this; //Field offset: 0x20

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
		public 下丒丐丛下丙与一丕(int <>1__state) { }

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

	private enum 丙东丅丕丗丕下丑业 : int
	{
		None = 0,
		Downloaded = 1,
		Downloading = 2,
		InQueue = 3,
		Paused = 4,
		ReadyForDownload = 5,
		Unavailable = 6,
	}

	private const string 世丝丗丒丏万丌一丈; //Field offset: 0x0
	private const string 丝丐且与世丗丘业丆; //Field offset: 0x0
	private 专丟丝且丅东丈一丂 丆不上丅丏世丆专东; //Field offset: 0x50
	[SerializeField]
	private List<UILabel> nameLabel; //Field offset: 0x58
	[SerializeField]
	private List<UILabel> downloadedSizeLabel; //Field offset: 0x60
	[SerializeField]
	private List<UILabel> percentLabel; //Field offset: 0x68
	[SerializeField]
	private List<UISprite> progressBar; //Field offset: 0x70
	[SerializeField]
	private GameObject statesHolder; //Field offset: 0x78
	[SerializeField]
	private GameObject stateReadyForDownload; //Field offset: 0x80
	[SerializeField]
	private GameObject stateFinished; //Field offset: 0x88
	[SerializeField]
	private GameObject stateDownloading; //Field offset: 0x90
	[SerializeField]
	private GameObject statePaused; //Field offset: 0x98
	[SerializeField]
	private GameObject stateInQueue; //Field offset: 0xA0
	[SerializeField]
	private Color downloadedMbColor; //Field offset: 0xA8
	[SerializeField]
	private Color totalMbColor; //Field offset: 0xB8
	[SerializeField]
	private List<GameObject> labelsAboveButton; //Field offset: 0xC8
	private 丙东丅丕丗丕下丑业 丂丞丑三下世丗丘丆; //Field offset: 0xD0
	private 专丟丝且丅东丈一丂 丛丙丟丝丕一丗丘丗; //Field offset: 0xD8
	private UILabel 上丙丟丅丛三下专丞; //Field offset: 0xE0
	private string 丌丆丂丝丏丄丒丐业; //Field offset: 0xE8

	internal 专丟丝且丅东丈一丂 丟三丘一不丘丞且丘
	{
		internal get { } //Length: 5
	}

	public AssetBundlesStateMonitorView() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_IncrementPriority() { }

	public void U_ShowBanner() { }

	internal static string 丁丙业丕一万万下丙() { }

	private void 七丘丟且丞业丂世业() { }

	[IteratorStateMachine(typeof(下丒丐丛下丙与一丕))]
	private IEnumerator 丈丙下三不丂丆丆下() { }

	internal void 三丄丕丟丕三业丞丝() { }

	private void 三下丈丞七丙丟丞丁() { }

	internal 专丟丝且丅东丈一丂 下专东丞东丞业世下() { }

	private void 丌丒业丟丝万世丌上() { }

	private void 丏丒世专丞丛且一丝() { }

	private void 丐丈丑一上丑丄不丙() { }

	internal void 丐上丒丂世上丑丈一() { }

	private void 丐东一东世丙万不业() { }

	private void 且丈丅三丌上丁丗丌() { }

	private void 且丒业下业且丑专一() { }

	private void 世丁专丐上专丘不上() { }

	private void 世丑且丛丞丅东丗丄(long 丘丕东东丗丘专丈丘, long 丕七上丗丅丅世丐丙) { }

	private void 丘世专丌丝丘七万丏(bool 下丗不丞丄丕丅丙丞) { }

	internal void 丙一丈丞上万丑业丝(专丟丝且丅东丈一丂 万七丆万丂一丑七丞) { }

	private void 丙丅丌一一与三丆丌() { }

	internal void 业上丌丑丝丟三丕与(string 东丕东丟丁东万丝丆, long 丘丕东东丗丘专丈丘, long 丕七上丗丅丅世丐丙, bool 三且专丗丕万丑丒上) { }

	private void 业丕丗世与世专与丞() { }

	private void 丛下丂丑世丄丙丗丛() { }

	private void 丝且丄丅丈上业七世() { }

}
