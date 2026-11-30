namespace PGCompany.GameModeEvents;

internal class 丈丈丙丁且东与不丕
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丂丐丒专丗不丛不不, Boolean> <>9__25_0; //Field offset: 0x8
		public static Func<丂丐丒专丗不丛不不, Boolean> <>9__33_0; //Field offset: 0x10
		public static Func<Object, Int32> <>9__41_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丄丟世丞丌丞丁丌丌(丂丐丒专丗不丛不不 e) { }

		internal int 丆一丄丐且专丌世与(object e) { }

		internal bool 丞下不丑且丏七下专(丂丐丒专丗不丛不不 e) { }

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

		internal GMEEventPlayerState(GMEEventPlayerState 东丏丝丘与丆七与丌) { }

		internal void 万丝丂丑丑丒丆丗丌(GMEEventPlayerState 东丏丝丘与丆七与丌) { }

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
		private void set_EventsState(Dictionary<Int32, GMEEventPlayerState> 丞丟丟上七丗不下丐) { }

		internal void 丕东丞三丗丄丌丅专(int 丂三丝丙专丈丒丁丝, GMEEventPlayerState 丂东丞丐业东世上丅) { }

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

		internal GMERewardSavedConditions(GMERewardSavedConditions 丆丞丑丛东丒丅丈丑) { }

		internal void 丆业丟丛东丒丂丝丞(GMERewardSavedConditions 丆丞丑丛东丒丅丈丑) { }

		internal bool 三丝丗三丛丛业不丕(GMERewardSavedConditions 丆丞丑丛东丒丅丈丑) { }

	}

	public class SavedParamsContainer
	{
		[SerializeField]
		internal List<Int32> EventsIds; //Field offset: 0x10

		public SavedParamsContainer() { }

	}

	[CompilerGenerated]
	private sealed class 丂且丐世下丗丏一丏
	{
		public string rawData; //Field offset: 0x10

		public 丂且丐世下丗丏一丏() { }

		internal object 丁丐丘丅丕业丄丞丕() { }

	}

	[CompilerGenerated]
	private sealed class 丅丝丒丐与丈丐丅丕
	{
		public bool imgUpdated; //Field offset: 0x10

		public 丅丝丒丐与丈丐丅丕() { }

		internal void 上丛丘万与丘丐丕业() { }

	}

	[CompilerGenerated]
	private sealed class 万丞且丙东丏丕丛丛
	{
		public 业与东丞七丛万且丝 mode; //Field offset: 0x10
		public string map; //Field offset: 0x18

		public 万丞且丙东丏丕丛丛() { }

		internal bool 丈丆丒一上不上业丛(丂丐丒专丗不丛不不 e) { }

		internal bool 丐世东与与且丂且世(丂丐丒专丗不丛不不 e) { }

	}

	[CompilerGenerated]
	private sealed class 丈丕丙上丅丛世丛丘
	{
		public string map; //Field offset: 0x10

		public 丈丕丙上丅丛世丛丘() { }

		internal bool 一专与业丞上丐丙丝(丂丐丒专丗不丛不不 e) { }

	}

	[CompilerGenerated]
	private sealed class 上一下丏不丝丑且丒
	{
		public int id; //Field offset: 0x10

		public 上一下丏不丝丑且丒() { }

		internal bool 七一丕世丞丛丛业丘(丂丐丒专丗不丛不不 e) { }

	}

	[CompilerGenerated]
	private sealed class 丐世东专东丛丌丒不
	{
		public int eventId; //Field offset: 0x10

		public 丐世东专东丛丌丒不() { }

		internal bool 三丌丗丑且丒上丒下(GMERewardSavedConditions c) { }

	}

	[CompilerGenerated]
	private sealed class 丕专三丘万且上丆丅
	{
		public 业与东丞七丛万且丝 mode; //Field offset: 0x10
		public string map; //Field offset: 0x18

		public 丕专三丘万且上丆丅() { }

		internal bool 丏丌上专丙丛七一与(丂丐丒专丗不丛不不 e) { }

		internal bool 丑不丐丂世丗上业世(丂丐丒专丗不丛不不 e) { }

	}

	[CompilerGenerated]
	private sealed class 丘丕丛丞丈业丌且世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丈丈丙丁且东与不丕 <>4__this; //Field offset: 0x20
		public ConfigId configId; //Field offset: 0x28
		private 丂且丐世下丗丏一丏 <>8__1; //Field offset: 0x30
		private 丅丝丒丐与丈丐丅丕 <>8__2; //Field offset: 0x38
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
		public 丘丕丛丞丈业丌且世(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丛丘万业业七丗丙世() { }

	}

	[CompilerGenerated]
	private sealed class 丙丕丆业丆与丒七东
	{
		public 业与东丞七丛万且丝 mode; //Field offset: 0x10
		public string map; //Field offset: 0x18

		public 丙丕丆业丆与丒七东() { }

		internal bool 七丞丝丁业东丂丁且(丂丐丒专丗不丛不不 e) { }

		internal bool 丞不丝丟丙丕丈丁下(丂丐丒专丗不丛不不 e) { }

	}

	[CompilerGenerated]
	private sealed class 丛丟丙丄业丗丐丆丗
	{
		public int id; //Field offset: 0x10

		public 丛丟丙丄业丗丐丆丗() { }

		internal bool 丂丈丘丏丄且与丛丑(丂丐丒专丗不丛不不 e) { }

	}

	[CompilerGenerated]
	private sealed class 东丘丆丘三丘丝丆丒
	{
		public int id; //Field offset: 0x10

		public 东丘丆丘三丘丝丆丒() { }

		internal bool 与上丞不下万丒上丗(丂丐丒专丗不丛不不 x) { }

	}

	internal const string 丅丈丆丂丅丆丈上丗; //Field offset: 0x0
	internal const string 丞丌丏丆丐丌东丙专; //Field offset: 0x0
	internal const string 丝专丈与丏丒丘丒丕; //Field offset: 0x0
	internal static readonly HashSet<String> 丐且下丙丘丅丏丞丛; //Field offset: 0x0
	private const string 丂一上丄丄世下且世; //Field offset: 0x0
	private static 丈丈丙丁且东与不丕 丑丝丈下下下丁丗丒; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 丂世丄丏东丛丅丝丅; //Field offset: 0x10
	[CompilerGenerated]
	private static bool <东丆丞且丈丅与丘丐>k__BackingField; //Field offset: 0x18
	private Coroutine 丌东丒不丄与丟丘丟; //Field offset: 0x10
	private Dictionary<Int32, Dictionary`2<String, Dictionary`2<String, Object>>> 丐东东丝丏不三东丁; //Field offset: 0x18
	private List<丂丐丒专丗不丛不不> 丛丈丝丙万丈丞世万; //Field offset: 0x20
	private readonly Dictionary<ConfigId, Int32> 丞业丁丕不世丌与丁; //Field offset: 0x28
	private 丂丐丒专丗不丛不不 丛丛东丒丑丆丐丏丕; //Field offset: 0x30
	private 丘丏丂丗丈丟丛丒上<GMERewardConditionProgressContainer> 丂丁丆业丝丒上业世; //Field offset: 0x38
	private 丘丏丂丗丈丟丛丒上<GMEPlayerState> 丄丒世世丑丕丁不丘; //Field offset: 0x40
	private 丘丏丂丗丈丟丛丒上<SavedParamsContainer> 丂丞丁丈上七丈丒丝; //Field offset: 0x48

	internal static event Action 丂世丄丏东丛丅丝丅
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal IEnumerable<丂丐丒专丗不丛不不> 丆不且丘不丐万万上
	{
		internal get { } //Length: 300
	}

	internal 丂丐丒专丗不丛不不 丑七丂丕丑丘丘三丕
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	internal static 丈丈丙丁且东与不丕 丒丘丆丒丟丕万东东
	{
		internal get { } //Length: 177
	}

	internal List<丂丐丒专丗不丛不不> 专丂丒专东丛丟丘专
	{
		internal get { } //Length: 5
	}

	internal static bool 丞丆丕丄丁丂下七丕
	{
		[CompilerGenerated]
		internal get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	private static 丈丈丙丁且东与不丕() { }

	private 丈丈丙丁且东与不丕() { }

	private List<String> 一三丅丕丌一丛三丗() { }

	internal 丂丐丒专丗不丛不不 丁丒丐丂三丛丁丁丆() { }

	private void 丂丗丏三丄三丕不专(object 丂且一丙丅丄丆丕下, 一丏丏丈东丒且上丂 三丆专丒丆丙丗丕上) { }

	private void 丂东不丂业丁上一七(丂丐丒专丗不丛不不 丐不万丞丒丆万东丁, bool 东丂下丁丕丆丄一丒) { }

	private void 丅下丅丅一世万业丝(ConfigId 丏七丛丙丞丑丝一专) { }

	internal void 丆七丒与专丛丝丑业(int 上三丗业丟上丆三丌) { }

	internal IEnumerable<丂丐丒专丗不丛不不> 万丏世丈丝丗一专丗(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝, string 东丂三丑不东一丛丙 = null) { }

	internal bool 万丗丝丂丙世丂丂下(string 丆丙与丞七且丘且万, int 上三丗业丟上丆三丌, bool 丏丌丅丝丘三丕丄丗 = true) { }

	[IteratorStateMachine(typeof(丘丕丛丞丈业丌且世))]
	private IEnumerator 丈三业万丒丛与不丁(ConfigId 丏七丛丙丞丑丝一专) { }

	private static 丒丐专专三世丛丒丒 丈东丕丆上且一丝三(string 与七七丁丛东东丆丞, string 丝丂一世不七丘三丝) { }

	public void 三丛丝丒丝丟丏丁丈() { }

	[CompilerGenerated]
	internal static void 三东万一丈下上一丏(Action 丞丟丟上七丗不下丐) { }

	internal List<GMERewardSavedConditions> 上下丒下丆丆丗丟下() { }

	internal IEnumerable<丂丐丒专丗不丛不不> 上丏三丏万丟丕专丟(string 东丂三丑不东一丛丙 = null) { }

	internal 丂丐丒专丗不丛不不 上丗丅一业丙丑丂东(string 世丅丐丆丘业丂丒丂) { }

	[CompilerGenerated]
	private static void 上丗上上丅丂丐丒丗(bool 丞丟丟上七丗不下丐) { }

	internal GMEPlayerState 上丘不丑丞丒丛丟丕() { }

	internal static void 丌丞丅丌丏丆丘下丆(Dictionary<String, Object> 三丕丕丗业丐丅业业, Nullable<东丗丝万世丝一丛丁> 上丂下丄丁且丄丈东, int 上三丗业丟上丆三丌, ref List<万丝七东万丗丁一且>& 下专万丞丌丘不不丂, ref List<丗与丘丗一三丞专下>& 上下丌万丌丛丌丄丟) { }

	private int 不下丒丏丝上丗万丞(丂丐丒专丗不丛不不 丈丞丗丞丞丂世丆丒, 丂丐丒专丗不丛不不 丅三丟丌不丙丙丆世) { }

	[CompilerGenerated]
	internal static void 丏丈丙七且丌丙丞专(Action 丞丟丟上七丗不下丐) { }

	private void 丏丒东与且丌丒丆丈() { }

	internal bool 丐丁丝丝丁下丌一丛(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝, string 东丂三丑不东一丛丙 = null) { }

	internal static 丈丈丙丁且东与不丕 丑下与丕一丈丅丁丛() { }

	internal T 丒丐一业丂丆丙丂专(int 上三丗业丟上丆三丌, string 丝丛业丅丄且丏丑丏, string 专丁业与丏丙丅丕丝 = null) { }

	internal IEnumerable<丂丐丒专丗不丛不不> 专丂丁世丟不丐丄丞() { }

	internal void 专丆世丛丝一下不丝(丂丐丒专丗不丛不不 丞丟丟上七丗不下丐) { }

	internal List<Int32> 专不丗与不丑丟丅丁() { }

	internal List<丂丐丒专丗不丛不不> 专且丏丑丞且丂业丐() { }

	internal void 丕丗专丗丞业专丏不(string 丒下丈丆丝一下七三, GMERewardConditionProgress 不三业一丝世业丙丛) { }

	internal bool 世下丝七丛丒丌上丛(丂丐丒专丗不丛不不 丟丙丗三丝业上丕丏) { }

	internal 丂丐丒专丗不丛不不 世不三专丏专丒丂万() { }

	private void 世丘业丁丙东丆丒丏() { }

	internal bool 丘丌不七丙专东丒丗() { }

	internal 丂丐丒专丗不丛不不 丘丐且丑丄丑丄丑世(int 丟丝万丏丟丑丈丗业) { }

	private GMERewardConditionProgress 业丆东丟上上一丐丆(int 上三丗业丟上丆三丌) { }

	[CompilerGenerated]
	internal static bool 丛且丄丆丝与上丂丐() { }

	internal List<丂丐丒专丗不丛不不> 丛丙丄丐世丝丂丘丑() { }

	internal IEnumerable<丂丐丒专丗不丛不不> 丝丕万东万专丞丙丏() { }

	internal List<丂丐丒专丗不丛不不> 丞丕丟丂丒丄丂丈下() { }

	[CompilerGenerated]
	private bool 丟一下丝丏不丕丕七(int 丟丝万丏丟丑丈丗业) { }

	internal 丂丐丒专丗不丛不不 丟丂一业上丈丐丅专(int 丟丝万丏丟丑丈丗业) { }

	internal List<GMERewardSavedConditions> 丟东丁上丙丛丟丑丘() { }

	internal IEnumerable<丂丐丒专丗不丛不不> 丟东万世不上且业丑(业与东丞七丛万且丝 丝丁业丂与丏丅丙丝, string 东丂三丑不东一丛丙 = null) { }

}
