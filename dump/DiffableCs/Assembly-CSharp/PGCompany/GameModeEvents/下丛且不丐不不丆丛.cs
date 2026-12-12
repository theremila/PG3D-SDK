namespace PGCompany.GameModeEvents;

internal class 下丛且不丐不不丆丛
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<世不上丒丈丅三丄丛, Boolean> <>9__25_0; //Field offset: 0x8
		public static Func<世不上丒丈丅三丄丛, Boolean> <>9__33_0; //Field offset: 0x10
		public static Func<Object, Int32> <>9__41_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丈不且世丅东丘与七(世不上丒丈丅三丄丛 e) { }

		internal int 丕丒东丒不丂丗丒丗(object e) { }

		internal bool 丞丄一丕丏丐丂丁三(世不上丒丈丅三丄丛 e) { }

	}

	public class GMEEventPlayerState
	{
		[SerializeField]
		internal int EventId; //Field offset: 0x10
		[SerializeField]
		internal bool Completed; //Field offset: 0x14
		[SerializeField]
		internal List<String> GettedRewards; //Field offset: 0x18
		[SerializeField]
		internal int GettedTime; //Field offset: 0x20

		internal GMEEventPlayerState() { }

		internal GMEEventPlayerState(GMEEventPlayerState 丏且三丆丘丗丙专与) { }

		internal void 丆七且丂丗七丕丄下(GMEEventPlayerState 丏且三丆丘丗丙专与) { }

	}

	public class GMEPlayerState : ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<Int32> _keys; //Field offset: 0x10
		[SerializeField]
		private List<GMEEventPlayerState> _values; //Field offset: 0x18
		[CompilerGenerated]
		private Dictionary<Int32, GMEEventPlayerState> <EventsState>k__BackingField; //Field offset: 0x20

		internal Dictionary<Int32, GMEEventPlayerState> EventsState
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		internal GMEPlayerState() { }

		[CompilerGenerated]
		internal Dictionary<Int32, GMEEventPlayerState> get_EventsState() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

		[CompilerGenerated]
		private void set_EventsState(Dictionary<Int32, GMEEventPlayerState> 丞丟丙丅下万丒丙七) { }

		internal void 世丈丟万丗丂丁世丒(int 丗东丝且丝丛丝不丂, GMEEventPlayerState 与丏丁与且丆丞丟丕) { }

	}

	public class GMERewardConditionProgressContainer
	{
		[SerializeField]
		public List<GMERewardSavedConditions> ConditionsContainer; //Field offset: 0x10

		public GMERewardConditionProgressContainer() { }

	}

	public class GMERewardSavedConditions
	{
		[SerializeField]
		public string ConditionId; //Field offset: 0x10
		[SerializeField]
		public GMERewardConditionProgress Progress; //Field offset: 0x18

		internal GMERewardSavedConditions() { }

		internal GMERewardSavedConditions(GMERewardSavedConditions 丄不一上丕丏丁七下) { }

		internal void 丅丅丏丅丆丁下丁一(GMERewardSavedConditions 丄不一上丕丏丁七下) { }

		internal bool 丟丏丁丅丅东三下丞(GMERewardSavedConditions 丄不一上丕丏丁七下) { }

	}

	public class SavedParamsContainer
	{
		[SerializeField]
		internal List<Int32> EventsIds; //Field offset: 0x10

		public SavedParamsContainer() { }

	}

	[CompilerGenerated]
	private sealed class 上丝丞上万东丛丒业
	{
		public int eventId; //Field offset: 0x10

		public 上丝丞上万东丛丒业() { }

		internal bool 七丆且丞丅三一丗业(GMERewardSavedConditions c) { }

	}

	[CompilerGenerated]
	private sealed class 丌丐丟上东丈东且丒
	{
		public string rawData; //Field offset: 0x10

		public 丌丐丟上东丈东且丒() { }

		internal object 丈丆丈丞丞丕上三业() { }

	}

	[CompilerGenerated]
	private sealed class 与丆丑丅世丞七一丒
	{
		public 与丁东一丛丕不丄丞 mode; //Field offset: 0x10
		public string map; //Field offset: 0x18

		public 与丆丑丅世丞七一丒() { }

		internal bool 丂丌且丂丅丙丛七丈(世不上丒丈丅三丄丛 e) { }

		internal bool 丈与丂丘丙丅世丗丛(世不上丒丈丅三丄丛 e) { }

	}

	[CompilerGenerated]
	private sealed class 丏丆世丑不丏丕丑不
	{
		public 与丁东一丛丕不丄丞 mode; //Field offset: 0x10
		public string map; //Field offset: 0x18

		public 丏丆世丑不丏丕丑不() { }

		internal bool 万丝丟丛东丑丘丅不(世不上丒丈丅三丄丛 e) { }

		internal bool 专世丝丅丗丟丅丙丟(世不上丒丈丅三丄丛 e) { }

	}

	[CompilerGenerated]
	private sealed class 丐丞万上丏丐丈不丌
	{
		public int id; //Field offset: 0x10

		public 丐丞万上丏丐丈不丌() { }

		internal bool 丝丘丑丙万与上业丞(世不上丒丈丅三丄丛 e) { }

	}

	[CompilerGenerated]
	private sealed class 丑与丞丈专丛丟丐且
	{
		public int id; //Field offset: 0x10

		public 丑与丞丈专丛丟丐且() { }

		internal bool 上万业东丌丌丙丈丅(世不上丒丈丅三丄丛 x) { }

	}

	[CompilerGenerated]
	private sealed class 丒丁丌丟与业丟丝丄
	{
		public bool imgUpdated; //Field offset: 0x10

		public 丒丁丌丟与业丟丝丄() { }

		internal void 丐丏丞丒三七丈上丒() { }

	}

	[CompilerGenerated]
	private sealed class 专与丑丑上丒丈业丁
	{
		public string map; //Field offset: 0x10

		public 专与丑丑上丒丈业丁() { }

		internal bool 下不丅三且下下丘一(世不上丒丈丅三丄丛 e) { }

	}

	[CompilerGenerated]
	private sealed class 且丞丞丁丕一丕下丟
	{
		public 与丁东一丛丕不丄丞 mode; //Field offset: 0x10
		public string map; //Field offset: 0x18

		public 且丞丞丁丕一丕下丟() { }

		internal bool 丏下且且世丄丗丂东(世不上丒丈丅三丄丛 e) { }

		internal bool 丏丞丗丅丂丂万不与(世不上丒丈丅三丄丛 e) { }

	}

	[CompilerGenerated]
	private sealed class 丕与一丑东丐业业万
	{
		public int id; //Field offset: 0x10

		public 丕与一丑东丐业业万() { }

		internal bool 丄东丆丈丌丛丗与丂(世不上丒丈丅三丄丛 e) { }

	}

	[CompilerGenerated]
	private sealed class 丝丗丁业七丏丝丝丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 下丛且不丐不不丆丛 <>4__this; //Field offset: 0x20
		public ConfigId configId; //Field offset: 0x28
		private 丌丐丟上东丈东且丒 <>8__1; //Field offset: 0x30
		private 丒丁丌丟与业丟丝丄 <>8__2; //Field offset: 0x38
		private int <version>5__2; //Field offset: 0x40
		private Task<Object> <parse>5__3; //Field offset: 0x48
		private Nullable<DateTime> <currentTime>5__4; //Field offset: 0x50
		private List<Object> <rootEvents>5__5; //Field offset: 0x60
		private int <i>5__6; //Field offset: 0x68
		private Enumerator<Int32, Dictionary<String, Dictionary`2<String, Object>>> <>7__wrap6; //Field offset: 0x70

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
		public 丝丗丁业七丏丝丝丝(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丞且下七且丒三且专() { }

	}

	internal const string 万三万三丕丘丛丘丌; //Field offset: 0x0
	internal const string 且专丗丌三业丅丛丙; //Field offset: 0x0
	internal const string 丄丐与下丁丒下东业; //Field offset: 0x0
	internal static readonly HashSet<String> 丈与业丌且世下丕丗; //Field offset: 0x0
	private const string 丄丝三丂丗业丞业丄; //Field offset: 0x0
	private static 下丛且不丐不不丆丛 丛丗丝丌丒专丘丏丂; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 丑且七不丌不丆七与; //Field offset: 0x10
	[CompilerGenerated]
	private static bool <世丑七丗丗丕万上丌>k__BackingField; //Field offset: 0x18
	private Coroutine 丕丗与丝丏丕丕与东; //Field offset: 0x10
	private Dictionary<Int32, Dictionary`2<String, Dictionary`2<String, Object>>> 万丈与丗丟丘丂丄丅; //Field offset: 0x18
	private List<世不上丒丈丅三丄丛> 业丒丕七丝丙丗丝丐; //Field offset: 0x20
	private readonly Dictionary<ConfigId, Int32> 世七丙丅丂丈丙丙丏; //Field offset: 0x28
	private 世不上丒丈丅三丄丛 东丗丗一丟与东万丞; //Field offset: 0x30
	private 丈一与与丂丁丏世丒<GMERewardConditionProgressContainer> 丂丘丒一上业丘丑业; //Field offset: 0x38
	private 丈一与与丂丁丏世丒<GMEPlayerState> 丌丈一一丏丐丈三丟; //Field offset: 0x40
	private 丈一与与丂丁丏世丒<SavedParamsContainer> 丄丄丐三且丌丏三丂; //Field offset: 0x48

	internal static event Action 丑且七不丌不丆七与
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static bool 丂东丕下下丒丙丈一
	{
		[CompilerGenerated]
		internal get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	internal List<世不上丒丈丅三丄丛> 丅世丞丒万丁丗七上
	{
		internal get { } //Length: 5
	}

	internal 世不上丒丈丅三丄丛 丏丁不一下丕丌丅丂
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	internal IEnumerable<世不上丒丈丅三丄丛> 丏三丙不丝丒丝世丕
	{
		internal get { } //Length: 300
	}

	internal static 下丛且不丐不不丆丛 丑一三丏不丞上丅万
	{
		internal get { } //Length: 177
	}

	private static 下丛且不丐不不丆丛() { }

	private 下丛且不丐不不丆丛() { }

	[CompilerGenerated]
	internal static void 一不丛东丑丌丗一丕(Action 丞丟丙丅下万丒丙七) { }

	internal bool 一丑丐万下丘且丐万(string 三与丟七丈丄丑丄万, int 丙丝不一且一七下丈, bool 丑丛与丘不丈不上世 = true) { }

	[CompilerGenerated]
	private bool 丁不丙专三丒丏上丒(int 三丄丛丛丌丂三丂丏) { }

	internal List<世不上丒丈丅三丄丛> 丂下丁丏丁丁丑丘一() { }

	internal List<Int32> 丂丏一丕丒丅一三丈() { }

	internal void 七丈丒丗丏丄与不上(string 丘丁七丌业丒万东丄, GMERewardConditionProgress 专一上丂丙七专丝丐) { }

	private void 七丑专上丝丕丟丙丄() { }

	[IteratorStateMachine(typeof(丝丗丁业七丏丝丝丝))]
	private IEnumerator 七专丂下三丂丞丘丕(ConfigId 丆丈丁业丄世丌丗丒) { }

	internal static void 七丙丝丒一丕东丁丛(Dictionary<String, Object> 七丆与丝丝丘世丕丏, Nullable<且且三丂东且不丘七> 世下丘东专丏丏业与, int 丙丝不一且一七下丈, ref List<丕丈丁丌丌丂东丆世>& 丗丂下丐东下一三丅, ref List<下不丐丁丂七丁丕丏>& 且与丂丒丂丕丈与丆) { }

	internal bool 丄一丑丄丗丙万东丘(世不上丒丈丅三丄丛 丝下丕丕上丌上七七) { }

	private List<String> 丄专丟丁且丘不丄一() { }

	internal List<GMERewardSavedConditions> 丅丙与丄东三且专万() { }

	private static 丞且丘一丄丆丕丐丈 丅丞丄且丛专丒丁七(string 丌丈丈丑丗三且三丂, string 专上丂丑七万丑上丂) { }

	internal bool 丆与丈专与丁丙丑不() { }

	internal 世不上丒丈丅三丄丛 万下丄丆丄丂丛七丝() { }

	internal IEnumerable<世不上丒丈丅三丄丛> 万丒丟丑丅丅业业与() { }

	private int 万丝三丄丁丂丅与丟(世不上丒丈丅三丄丛 丛丟丆丅丆丞丟丗丁, 世不上丒丈丅三丄丛 世下业丈东丟万丝丂) { }

	internal void 丈七丘三且丕丁世丟(世不上丒丈丅三丄丛 丞丟丙丅下万丒丙七) { }

	private void 丈专且下丙丑丐丒丏(object 丑丝东不且丂七且丞, 丞丞丐丐丑丘下世下 丝一丒丙丕丄一丙丙) { }

	internal IEnumerable<世不上丒丈丅三丄丛> 丈丟丄丝丛世不丕丘() { }

	internal List<GMERewardSavedConditions> 三丝丞丛专丘丘丝下() { }

	internal IEnumerable<世不上丒丈丅三丄丛> 上丏丄丗丛且丟丗丁(string 丐且丈丑丏丌专丂不 = null) { }

	public void 下丄丏万业三世与丕() { }

	internal 世不上丒丈丅三丄丛 下丑丕丝丙丘与三七(string 万丙且丕丑丛丕下下) { }

	internal static 下丛且不丐不不丆丛 丌丗丆丌不丑丝世下() { }

	[CompilerGenerated]
	internal static void 丐三世东一丝丁丐丄(Action 丞丟丙丅下万丒丙七) { }

	internal 世不上丒丈丅三丄丛 丐业丅专丝丒丕丐丏(int 三丄丛丛丌丂三丂丏) { }

	internal GMEPlayerState 专三丕一上丆丒不与() { }

	private GMERewardConditionProgress 专上一丁一丞丁丘下(int 丙丝不一且一七下丈) { }

	internal IEnumerable<世不上丒丈丅三丄丛> 丗且丛丙三丙七丟丌(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛, string 丐且丈丑丏丌专丂不 = null) { }

	[CompilerGenerated]
	internal static bool 丗丟上丐丂专丐东丛() { }

	internal 世不上丒丈丅三丄丛 且丌与丌丑丆丈丘丑(int 三丄丛丛丌丂三丂丏) { }

	[CompilerGenerated]
	private static void 世丆与丏丕七丏丝丂(bool 丞丟丙丅下万丒丙七) { }

	internal IEnumerable<世不上丒丈丅三丄丛> 丙世世丌丆丌丑丐丐(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛, string 丐且丈丑丏丌专丂不 = null) { }

	private void 业丟丄丟世且丂丄与(世不上丒丈丅三丄丛 业七丅丌专世丛一丟, bool 丅丐丛丛丞丟万丆丕) { }

	internal List<世不上丒丈丅三丄丛> 丛丏丆业丆丛丁与丈() { }

	internal List<世不上丒丈丅三丄丛> 东不且七丙丌七丛七() { }

	internal 世不上丒丈丅三丄丛 东丘业下下丏与丗万() { }

	internal void 丝丕万丕丐丝丏丘丁(int 丙丝不一且一七下丈) { }

	private void 丞丁丈丕不丟且不丏(ConfigId 丆丈丁业丄世丌丗丒) { }

	internal T 丞丘丕丂丕丆丆不丞(int 丙丝不一且一七下丈, string 七丒不世万三与丙丌, string 丕丛上丛与丆丝丝丞 = null) { }

	internal bool 丞业业业丗丕丐丝丘(与丁东一丛丕不丄丞 丞东三丈丏不与丟丛, string 丐且丈丑丏丌专丂不 = null) { }

	private void 丟丕丛丅丄世丙丆丂() { }

}
