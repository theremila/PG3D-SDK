namespace Rilisoft;

public class 丘丌丑专七专七世丈 : 丌丙不丐丙且丕三业, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<丕丂丛与丄丅丞丟丟, 业丒上丁丁丁丙丒丅> <>9__251_0; //Field offset: 0x8
		public static Func<丕丗东丑丒专丒丆丛, Boolean> <>9__324_0; //Field offset: 0x10
		public static Func<上上世丏丟丁丝一三, Boolean> <>9__336_0; //Field offset: 0x18
		public static Func<GameEventChestData, IEnumerable`1<GameEventItemContainerData>> <>9__393_0; //Field offset: 0x20
		public static Func<GameEventItemContainerData, IEnumerable`1<GameEventItemData>> <>9__393_1; //Field offset: 0x28
		public static Func<GameEventItemData, Boolean> <>9__393_2; //Field offset: 0x30
		public static Func<GameEventItemData, 丁丁专丙丐东与丛丅> <>9__393_3; //Field offset: 0x38
		public static Predicate<上上世丏丟丁丝一三> <>9__400_0; //Field offset: 0x40
		public static Func<上上世丏丟丁丝一三, Int32> <>9__403_0; //Field offset: 0x48
		public static Func<上上世丏丟丁丝一三, Boolean> <>9__403_1; //Field offset: 0x50
		public static Func<上上世丏丟丁丝一三, Int32> <>9__404_0; //Field offset: 0x58
		public static Func<上上世丏丟丁丝一三, Boolean> <>9__404_3; //Field offset: 0x60
		public static Func<上上世丏丟丁丝一三, Boolean> <>9__404_1; //Field offset: 0x68
		public static Func<上上世丏丟丁丝一三, Int32> <>9__404_2; //Field offset: 0x70
		public static Func<GameEventItemContainer, Boolean> <>9__408_0; //Field offset: 0x78
		public static Func<GameEventItemContainer, Boolean> <>9__408_1; //Field offset: 0x80
		public static Predicate<GameEventItemContainer> <>9__409_1; //Field offset: 0x88
		public static Predicate<GameEventItemContainer> <>9__409_2; //Field offset: 0x90
		public static Func<GameEventItemContainer, Boolean> <>9__409_3; //Field offset: 0x98
		public static Func<GameEventItemContainer, Boolean> <>9__409_4; //Field offset: 0xA0
		public static Func<GameEventItemContainer, Single> <>9__409_0; //Field offset: 0xA8
		public static Func<GameCurrencyData, Int32> <>9__425_0; //Field offset: 0xB0

		private static <>c() { }

		public <>c() { }

		internal bool 丁三丒下丏丅丟丞与(丕丗东丑丒专丒丆丛 t) { }

		internal float 丁丝丗丝丟丁丒不丞(GameEventItemContainer container) { }

		internal int 七一丑丞丂丄丗下丒(上上世丏丟丁丝一三 c) { }

		internal bool 丅丞丒丈丟丛丝世丞(上上世丏丟丁丝一三 chest) { }

		internal 丁丁专丙丐东与丛丅 丆下一丅丁与丏七丄(GameEventItemData i) { }

		internal bool 丆丝七丗万丑丑世专(GameEventItemContainer c) { }

		internal bool 三丆七丐东专丛丈丐(上上世丏丟丁丝一三 c) { }

		internal int 与丑丅万丄东丞万七(上上世丏丟丁丝一三 c) { }

		internal bool 丏万世业丐丂丄丏丞(GameEventItemContainer container) { }

		internal int 丏丗且丌丑下丝丒不(GameCurrencyData c) { }

		internal bool 丒东三丞专不三丌丗(上上世丏丟丁丝一三 c) { }

		internal bool 丕三丈丄丈丂丈不丐(GameEventItemContainer c) { }

		internal bool 世三业丛丗七与丈丒(上上世丏丟丁丝一三 c) { }

		internal bool 丘三丄丗万世丛且一(GameEventItemContainer c) { }

		internal void 丙丆丝世丌万丙一且(丕丂丛与丄丅丞丟丟 <p0>, 业丒上丁丁丁丙丒丅 <p1>) { }

		internal bool 丙丌丂东三丘丞与且(上上世丏丟丁丝一三 c) { }

		internal bool 业不下上丙丗丐东上(GameEventItemContainer container) { }

		internal IEnumerable<GameEventItemData> 业丏丄丅业下东丗丙(GameEventItemContainerData ic) { }

		internal int 丝丛且专专丁丄万东(上上世丏丟丁丝一三 c) { }

		internal IEnumerable<GameEventItemContainerData> 丞不不业丏专丅丑丕(GameEventChestData c) { }

		internal bool 丟下丈丘丄不丑下丏(GameEventItemData i) { }

		internal bool 丟丙东丑一业丄丒丞(GameEventItemContainer c) { }

	}

	internal class FreeSpin : ISerializationCallbackReceiver
	{
		internal enum 丑丐三一三专丙专丝 : int
		{
			Simple = 0,
			Award = 10,
		}

		[SerializeField]
		private int _spinsCount; //Field offset: 0x10
		[SerializeField]
		public int ChestId; //Field offset: 0x14
		private 丁丕三丟业丟七专不 SpinsCountSalted; //Field offset: 0x18
		[SerializeField]
		public 丑丐三一三专丙专丝 Type; //Field offset: 0x20

		public int SpinsCount
		{
			 get { } //Length: 11
			 set { } //Length: 69
		}

		public FreeSpin() { }

		public int get_SpinsCount() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

		public void set_SpinsCount(int 丞丟丟上七丗不下丐) { }

		public static FreeSpin 丆三丅丙七丂丕丌万(Dictionary<String, Object> 上七丝丑丛丟不东丌) { }

		public static List<FreeSpin> 丈丈一丙与丈一丝一(List<Object> 七丄丂丞丂东丝丂与) { }

		public static List<Object> 下业丂专丆丘世丙上(List<FreeSpin> 丘丟丛丟一丁丆且丞) { }

		public Dictionary<String, Object> 业三丒丏丗专丗与丁() { }

	}

	[CompilerGenerated]
	private sealed class 丁丏丘丁丘万与专丌
	{
		public 业与东丞七丛万且丝 gameMode; //Field offset: 0x10

		public 丁丏丘丁丘万与专丌() { }

		internal bool 丆丌丕丟丏丕丆且世(GameEventRewardData r) { }

	}

	[CompilerGenerated]
	private sealed class 丅专丁专丅世丈三七
	{
		public GameEventChestData chestData; //Field offset: 0x10

		public 丅专丁专丅世丈三七() { }

		internal bool 七专丅上专丆专世万(上上世丏丟丁丝一三 c) { }

		internal bool 丘丂丕丕万一丌丒一(上上世丏丟丁丝一三 c) { }

	}

	[CompilerGenerated]
	private sealed class 丈丆七世七丞业上七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丘丌丑专七专七世丈 <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <waitForRealSeconds>5__2; //Field offset: 0x28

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
		public 丈丆七世七丞业上七(int <>1__state) { }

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
	private sealed class 上丕丕丝丂丐下七万
	{
		public GameEventItemData c; //Field offset: 0x10

		public 上丕丕丝丂丐下七万() { }

		internal void 丑丂丏且丟丛七丟丕(丂七丙丟丛东丄丑丑 v) { }

	}

	[CompilerGenerated]
	private sealed class 不七丙丆丑丙七丁三
	{
		public EventCurrency actualBonus; //Field offset: 0x10

		public 不七丙丆丑丙七丁三() { }

		internal bool 丄丁丅丂丟丒三上万(GameCurrencyData p) { }

	}

	[CompilerGenerated]
	private sealed class 业下丙不世丅丌丈丙
	{
		public 上上世丏丟丁丝一三 chest; //Field offset: 0x10

		public 业下丙不世丅丌丈丙() { }

		internal bool 丒东东丕丒世专丂丝(GameEventChestData c) { }

	}

	[CompilerGenerated]
	private sealed class 东丁丛七丁一世上一
	{
		public GameEventItemData lr; //Field offset: 0x10

		public 东丁丛七丁一世上一() { }

		internal void 丄丙三三丒世丕专三(丂七丙丟丛东丄丑丑 v) { }

	}

	[CompilerGenerated]
	private sealed class 东世丛一专丂世专丘
	{
		public int chestId; //Field offset: 0x10
		public Func<上上世丏丟丁丝一三, Boolean> <>9__0; //Field offset: 0x18

		public 东世丛一专丂世专丘() { }

		internal bool 丕上丆上丝与与东不(上上世丏丟丁丝一三 ch) { }

		internal bool 世丁专丅丆七丌丐丞(上上世丏丟丁丝一三 c) { }

	}

	[CompilerGenerated]
	private sealed class 丟丆三东东丆专不丗
	{
		public 丗丟丈万丒丝丙丐丅 tmpDroppedItem; //Field offset: 0x10
		public Predicate<GameEventItem> <>9__6; //Field offset: 0x18

		public 丟丆三东东丆专不丗() { }

		internal bool 丛丞一丐丄且世丛丘(GameEventItem it) { }

		internal bool 东三丕世丈三丛丘丂(GameEventItemContainer container) { }

	}

	[CompilerGenerated]
	private sealed class 丟下丞丌丁与上三东
	{
		public GameEventItem item; //Field offset: 0x10

		public 丟下丞丌丁与上三东() { }

		internal bool 七丏业世且丗丑丘丌(上上世丏丟丁丝一三 c) { }

		internal bool 丐下丞专七丂丑丙丐(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private static Action<Int32> 万业丞丐丐丆上丐丛; //Field offset: 0x0
	internal const string 东专丕世丑东不丈丙; //Field offset: 0x0
	internal const string 世且丁且丗东不丛丟; //Field offset: 0x0
	internal const string 三丏丒丐且且丏七专; //Field offset: 0x0
	internal const string 丝丐丆丞丅丈丆一专; //Field offset: 0x0
	internal const string 丞世丏与三一下七一; //Field offset: 0x0
	internal const string 不丐七丝丁丁丄专丐; //Field offset: 0x0
	internal const string 丟丂与上丞丕丑丒上; //Field offset: 0x0
	internal const string 丒丌丈丗丂丘专丏东; //Field offset: 0x0
	internal const string 丏丂丝丕丟丌业专与; //Field offset: 0x0
	internal const string 丘丌丐上丄丏丆专专; //Field offset: 0x0
	internal const string 一丁专丒与三丙三丈; //Field offset: 0x0
	internal const string 东丏丒世丞下三丂丕; //Field offset: 0x0
	internal const string 下七丑与丙与世业业; //Field offset: 0x0
	internal const string 世上丌丁与世丛丕不; //Field offset: 0x0
	internal const string 不丙丛丟丁丘上丒且; //Field offset: 0x0
	internal const string 丝不丏上丗一七丒丁; //Field offset: 0x0
	internal const string 上丒丟一丒与丕丌三; //Field offset: 0x0
	internal const string 丌业丒丂世丟业丏丏; //Field offset: 0x0
	internal const string 上丅万丞丈一丑丗丏; //Field offset: 0x0
	internal const string 丛上丙丆与丌世东东; //Field offset: 0x0
	internal const string 丞三一丐丄一丁丂上; //Field offset: 0x0
	internal const string 丅丘丐七东丅丏丛专; //Field offset: 0x0
	internal const string 丄七丈丕不丝丏丌丕; //Field offset: 0x0
	internal const string 七下丏下业丄丄丙专; //Field offset: 0x0
	internal const string 七丟业丌三与一与业; //Field offset: 0x0
	internal const string 丅丂丅且丛丘业丏丘; //Field offset: 0x0
	internal const string 丗丌专丏丕丗丌丒丁; //Field offset: 0x0
	internal const string 专不三业丅一丙丒丟; //Field offset: 0x0
	internal const string 丞丞丝东丆不丁业丂; //Field offset: 0x0
	internal const string 一下东万丂丆与不上; //Field offset: 0x0
	internal const string 丒丞丆丗丒东丛丏丒; //Field offset: 0x0
	internal const string 丈与不世丞丛丆专业; //Field offset: 0x0
	internal const string 丁七丝下业一东丛丗; //Field offset: 0x0
	internal const string 丏丆丏丑下丆丕丝业; //Field offset: 0x0
	internal const string 丁丑丙丗业丞丆丛一; //Field offset: 0x0
	internal const string 不与专万丗七不专东; //Field offset: 0x0
	internal const string 且丟丕丐丆专七且丘; //Field offset: 0x0
	internal const string 丈丘业世世丏丆丌丄; //Field offset: 0x0
	internal const string 丈丂丄不丝丁丘丅东; //Field offset: 0x0
	internal const string 万丄与一丅丅丙丆东; //Field offset: 0x0
	internal const string 丛丞丄丕业一丗丐丈; //Field offset: 0x0
	internal const string 丐丕丐业专丑业业丘; //Field offset: 0x0
	internal const string 一上东丑世丘丂世丑; //Field offset: 0x0
	internal const string 上丒万丁三不丗东一; //Field offset: 0x0
	internal const string 下丕丄下专丘七丏丘; //Field offset: 0x0
	internal const string 一上世七丂丁丆东三; //Field offset: 0x0
	internal const string 丝丙丂丐丈丙丝丑丞; //Field offset: 0x0
	internal const string 丆丈丑丝丌丄丗与丐; //Field offset: 0x0
	internal const string 丈丆上丌万三下丕丏; //Field offset: 0x0
	internal const string 丌东丌丟东丂丟丗丘; //Field offset: 0x0
	internal const string 丂丈丈丘丝丗万丁且; //Field offset: 0x0
	internal const string 丕丌丞丏上万丟三丒; //Field offset: 0x0
	internal const string 丌丐丑丄丑与丟丂丗; //Field offset: 0x0
	internal const string 东业一专一丑丕丆且; //Field offset: 0x0
	internal const string 丌不丌不一丄下专丁; //Field offset: 0x0
	internal const string 丄丝丕丅丕丅丗丄丏; //Field offset: 0x0
	internal const string 丈丅万一世三世且且; //Field offset: 0x0
	internal const string 三且丐且丞丙一世且; //Field offset: 0x0
	internal const string 丂下丟丁丏上丞丏下; //Field offset: 0x0
	internal const string 下丛丏丕丏与与与丑; //Field offset: 0x0
	internal const string 不丄且下三丕业丙东; //Field offset: 0x0
	internal const string 丕且丏下下专丝下万; //Field offset: 0x0
	internal const string 丁一上一丝丛丛世一; //Field offset: 0x0
	internal const string 丞与丏上丝丒且丏丆; //Field offset: 0x0
	internal const string 丄丛丏七下丕丟丞丐; //Field offset: 0x0
	internal const string 丟丝丄且丛丒丛丝丞; //Field offset: 0x0
	internal const string 万丄万丐七三且丌丅; //Field offset: 0x0
	internal const string 丒丏丒丆丟丘万不三; //Field offset: 0x0
	internal const string 丙丅业丟上万世三丑; //Field offset: 0x0
	internal const string 与丅丐丂丂丞专不丂; //Field offset: 0x0
	internal const string 东一丟世丆三丕丞丂; //Field offset: 0x0
	internal const string 丄丝且不上丟东丅丌; //Field offset: 0x0
	internal const string 与丅丈丟丝业专业丑; //Field offset: 0x0
	internal const string 丅丅丁专丑世丅丏丈; //Field offset: 0x0
	internal const string 东丞与丞东丆丂丆丘; //Field offset: 0x0
	internal const string 丆丁丐丗三与上丒丝; //Field offset: 0x0
	internal const string 丁与丗丑丐丒且一业; //Field offset: 0x0
	internal const string 丝万丈丌丞上世丏专; //Field offset: 0x0
	public const string 丙丙丕业丆丗丅丁专; //Field offset: 0x0
	internal const int 丈丈丂且丌丛业不丌; //Field offset: 0x0
	internal const string 丑丂一丆且专丏丟万; //Field offset: 0x0
	internal const string 世七丗丘丈三东一丅; //Field offset: 0x0
	internal const string 丅下专下且丕丒专丞; //Field offset: 0x0
	internal const string 丄上丒丆丝且丛一丙; //Field offset: 0x0
	internal const string 一下丄丄丁丆丞丂丝; //Field offset: 0x0
	internal const string 丝丈业万丂专丄且世; //Field offset: 0x0
	internal const string 丅丐丘丅专丘丛万丏; //Field offset: 0x0
	internal const string 丄丕丅万丈丗丑丐不; //Field offset: 0x0
	internal const string 上与下丄丄丐丝丝业; //Field offset: 0x0
	internal const string 万不专丄不丆丁三丗; //Field offset: 0x0
	internal const string 丗丑下丛东丟丂丅丛; //Field offset: 0x0
	internal const string 丆丛丆丒丝丒丝上丁; //Field offset: 0x0
	internal const string 世丝丆丄且下丙丌丆; //Field offset: 0x0
	internal const string 三丂丁丕下丆丛丂丙; //Field offset: 0x0
	internal const string 三丞与丏丒丗丂专世; //Field offset: 0x0
	internal const string 丈丞丐一世下业丟丅; //Field offset: 0x0
	internal const string 丑丆上丛丘丄东世不; //Field offset: 0x0
	internal const string 丕丈丗丆丁下丕万不; //Field offset: 0x0
	internal const string 上丘且下丌丑下丁丂; //Field offset: 0x0
	internal const string 一与丄丞丄不丞世丘; //Field offset: 0x0
	internal const string 不三三与丂丙一业丞; //Field offset: 0x0
	internal const string 丑丌丄下丟丏世丘业; //Field offset: 0x0
	internal const string 丐上丛专丘丐丑且丐; //Field offset: 0x0
	internal const string 丙且专丕丑丑丛丛丐; //Field offset: 0x0
	internal const string 丟专丗丝丆丙与与丙; //Field offset: 0x0
	internal const string 三丟丒上一丝丄丂与; //Field offset: 0x0
	internal const string 与一七丑且丝丂丒丙; //Field offset: 0x0
	internal const string 与丈丑丘丝丑丆丐丐; //Field offset: 0x0
	internal const string 一丘业丗丁世丏丟万; //Field offset: 0x0
	internal const string 丐丁丏上丛一一世丐; //Field offset: 0x0
	internal const string 丐七三七丂丒一丈丌; //Field offset: 0x0
	internal const string 丒丌不万丁三丟丛丑; //Field offset: 0x0
	internal const string 不丌丕丅世丟丏丄上; //Field offset: 0x0
	internal const string 下三丛丏业三业一不; //Field offset: 0x0
	internal const string 丄三丅不丈丛世丏与; //Field offset: 0x0
	internal const string 业七万三丅专丟丛业; //Field offset: 0x0
	internal const string 丅丒丈丗丟七与三万; //Field offset: 0x0
	internal const string 丂丗丘丈与与下丘丅; //Field offset: 0x0
	internal const string 一丝丝丙丑丐丄丂与; //Field offset: 0x0
	internal const string 丁丄丒丄丟万世丆丁; //Field offset: 0x0
	internal const string 专不丙丂丄丘丑七上; //Field offset: 0x0
	internal const string 专东丕丙七不丗一上; //Field offset: 0x0
	internal const string 东下且与专丞丟东且; //Field offset: 0x0
	internal const string 丕丏丗丁万丞丆丂且; //Field offset: 0x0
	internal const string 丈丁下业丅不丂丈丈; //Field offset: 0x0
	internal const string 丁下上上丑上万世东; //Field offset: 0x0
	internal const string 世丟丟丕万专丑下丙; //Field offset: 0x0
	internal const string 七丌丌丑丐丆三丁丟; //Field offset: 0x0
	internal const string 业且丗且业丟七东丝; //Field offset: 0x0
	internal const string 丒丄丏丁丙丒丘丒丙; //Field offset: 0x0
	internal const string 丟丑丒丂且丒丈丝丅; //Field offset: 0x0
	internal const string 丝丗丐与丈业世专专; //Field offset: 0x0
	internal const string 七丒世丗丆丅业丐丙; //Field offset: 0x0
	internal const string 丌丈丟丌专丆丐丕丏; //Field offset: 0x0
	internal const string 丟东丂专丁七不一丁; //Field offset: 0x0
	internal const string 与丞丂丏丘丁万丄丈; //Field offset: 0x0
	internal const string 丞丌三一不丆与不丒; //Field offset: 0x0
	internal const string 丑东丏丄丌丐东丕东; //Field offset: 0x0
	internal const string 丞丗丘丛业丄一丏业; //Field offset: 0x0
	internal const string 丒丝丁一业专丙丑丛; //Field offset: 0x0
	internal const string 丂万不不丘丂七丙丕; //Field offset: 0x0
	internal const string 丝丛丒七且丛业万丐; //Field offset: 0x0
	internal const string 东不丄三丛与丆且丈; //Field offset: 0x0
	internal const string 丅下且丝丌丗世不丈; //Field offset: 0x0
	internal const string 丛丆丘丘业丅一丝丅; //Field offset: 0x0
	internal const string 一丕丌丈丛一三丛丑; //Field offset: 0x0
	internal const string 且下三一丒丈丌丆不; //Field offset: 0x0
	internal const string 丈七上七丛专与丛丗; //Field offset: 0x0
	internal const string 丗一一不东不丐不三; //Field offset: 0x0
	internal const string 丟万丟丑丆丈丄丒丂; //Field offset: 0x0
	internal const string 专世丂丄三丒丙丑丌; //Field offset: 0x0
	internal const string 三一丂且丞丑丂不丕; //Field offset: 0x0
	internal const string 专丟丁丙丛丞丘且专; //Field offset: 0x0
	internal const string 与业丟丘丗丞丞丛专; //Field offset: 0x0
	internal const string 与丑丛丅业丂丆丈世; //Field offset: 0x0
	internal const string 丅丁不丛丙不丞丌丆; //Field offset: 0x0
	internal const string 下世东三一丄丈丐业; //Field offset: 0x0
	internal const string 丙丟东专丞且丝丟丂; //Field offset: 0x0
	internal const string 丝丞丐三不世丝丗丂; //Field offset: 0x0
	internal const string 丛丙丌丁丄业三丁上; //Field offset: 0x0
	internal const string 丟丟且不上东丌世丌; //Field offset: 0x0
	internal const string 下丕丏丟丘丞丁丒丈; //Field offset: 0x0
	internal const string 不丛丛丞业丛丄不且; //Field offset: 0x0
	internal const string 丐丗丈一上一上丙与; //Field offset: 0x0
	internal const string 东万七丗万下丝丌下; //Field offset: 0x0
	internal const string 东丝万且丂丗万专丟; //Field offset: 0x0
	internal const string 丘丕东丂丘丟丁丐上; //Field offset: 0x0
	internal const string 丕丘丑丛业丛且东丑; //Field offset: 0x0
	internal const string 丄丅三丏三丏不丙专; //Field offset: 0x0
	internal const string 上丙且丏丒丆不丈丅; //Field offset: 0x0
	internal const string 丈且丈三丌丗丌七丈; //Field offset: 0x0
	internal const string 且丝丕一丟丁丐丆丕; //Field offset: 0x0
	internal const string 专一丗上下丒丟丞东; //Field offset: 0x0
	internal const string 业丒丌且丏丗丁丆丒; //Field offset: 0x0
	internal const string 丞丝上丈丕丙一丝丆; //Field offset: 0x0
	internal const string 丘一丁七万与丂世丞; //Field offset: 0x0
	internal const string 一三下丞丛不下丞丘; //Field offset: 0x0
	internal const string 丒与丌一丈丒丒上丄; //Field offset: 0x0
	internal const string 七丞专丘东丙丄万丕; //Field offset: 0x0
	internal const string 丕丝业丑丄丕七东丘; //Field offset: 0x0
	internal const string 一一丘丕丟不业丂丑; //Field offset: 0x0
	internal const string 世丘丑丝丂丝丑丗世; //Field offset: 0x0
	internal const string 丞丝上丛上上丐丑世; //Field offset: 0x0
	internal const string 丟与世三丑丅下上且; //Field offset: 0x0
	internal const string 丆不万丌不丄丟丂丒; //Field offset: 0x0
	internal const string 丁丒万丑上丕上丏三; //Field offset: 0x0
	internal const string 丒丘丗丗丝上东一丏; //Field offset: 0x0
	internal const string 丐丛丗丄丛世上丕世; //Field offset: 0x0
	internal const string 一丛丈且且丂东丏丄; //Field offset: 0x0
	internal const string 三东丝丙丕丕丗七丛; //Field offset: 0x0
	internal const string 丄与丕丂且丂丆丟丟; //Field offset: 0x0
	internal const string 丆丄七丂丞丑丝不丅; //Field offset: 0x0
	internal const string 丒丘丒下下丈世丙七; //Field offset: 0x0
	internal const string 丛业丑丒七丂丕东丂; //Field offset: 0x0
	internal const string 与丕东一三万与丐丌; //Field offset: 0x0
	internal const string 万且丂三丑一丁丕丛; //Field offset: 0x0
	internal const string 不世世丑丈丕丛不丌; //Field offset: 0x0
	internal const string 丘丆丗丐七万丝丐丟; //Field offset: 0x0
	internal const string 丘丘且业丅丅丛丐七; //Field offset: 0x0
	internal const string 不丝万东丒七丑丗七; //Field offset: 0x0
	internal const string 不丛丁丕丟三不世一; //Field offset: 0x0
	internal const string 专七与丐且丗丙丁丏; //Field offset: 0x0
	internal const string 丟与丆丟丕丙丕万不; //Field offset: 0x0
	internal const string 与下丁丐丛上丁七丆; //Field offset: 0x0
	internal const string 丟丌且不丘丗丈业业; //Field offset: 0x0
	internal const string 三不丂下丁与丘丌七; //Field offset: 0x0
	internal const string 丕七丘丐丞丗丘丑一; //Field offset: 0x0
	internal const string 丈丆丟专丅丏万下丁; //Field offset: 0x0
	internal const string 丑世上丞业丅丆丈丂; //Field offset: 0x0
	internal const string 丞丑三丏丅丐不上丝; //Field offset: 0x0
	internal const string 不业丅丆丐丞丟一丑; //Field offset: 0x0
	internal const string 东万丑丈不丙世丁丙; //Field offset: 0x0
	internal const string 世不丁七东丛丅丞万; //Field offset: 0x0
	internal const string 丞一丆与丟三一丁丌; //Field offset: 0x0
	internal const string 丄丐三丗丁丑下丏丛; //Field offset: 0x0
	internal const string 丟丂丄丟丂万一丈专; //Field offset: 0x0
	internal const string 丌丙一丗丂丟丞丗丟; //Field offset: 0x0
	internal const string 丄与上三且下丅下丌; //Field offset: 0x0
	internal const string 下上丈丁上丝丂七丕; //Field offset: 0x0
	internal const string 丒三东专与三丆一下; //Field offset: 0x0
	internal const string 业七丄丞丂丙丝东万; //Field offset: 0x0
	internal const string 七世丕东丗丑丄万东; //Field offset: 0x0
	internal const string 与丗丑丞丕业三世业; //Field offset: 0x0
	public static Action<GameEventType, 上上世丏丟丁丝一三, Int32> 丟七东七丅丟丒丅专; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 丂专丌七丆丏丆三上; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<GameEventType, 丂七丙丟丛东丄丑丑> 丞下丆专丆万下丆丙; //Field offset: 0x18
	[CompilerGenerated]
	private static Action 丐丒丞与上丑丟丘丁; //Field offset: 0x20
	private 丁丕三丟业丟七专不 丑与丘丙丁一丒下上; //Field offset: 0x10
	[CompilerGenerated]
	private Dictionary<String, Object> <丒七三丂世业且与丅>k__BackingField; //Field offset: 0x18
	private List<丕丗东丑丒专丒丆丛> 丞与丗丛世不丝丞不; //Field offset: 0x20
	private List<上上世丏丟丁丝一三> 丁丅与且一丈丛丂一; //Field offset: 0x28
	private List<上上世丏丟丁丝一三> 丝丗三业世且东丝丙; //Field offset: 0x30
	public string 丛与不与万丄丘丏丌; //Field offset: 0x38
	private string 丗丏丂下丕专下丏丙; //Field offset: 0x40
	private string 丌丆丈丕丞与丐丝丁; //Field offset: 0x48
	private string 丗丕丘丄丌与丕且且; //Field offset: 0x50
	private 丙丗丈与东不丗下万 丁丅东不丛丆丕三与; //Field offset: 0x58
	private 丙丗丈与东不丗下万 下七七丒丐不丒世世; //Field offset: 0x60
	private 丙丗丈与东不丗下万 丈丌且丞上上业丘丘; //Field offset: 0x68
	private 丙丗丈与东不丗下万 丝业丒万三丅丗东七; //Field offset: 0x70
	private float 丗七丅丈且丅丗专业; //Field offset: 0x78
	private string 丁丆世丈丐丗丅丟丕; //Field offset: 0x80
	private Nullable<DateTime> 丑一与丌一上丗丙三; //Field offset: 0x88
	private int 丄下与丑丏业丆三丐; //Field offset: 0x98
	private Coroutine 七丙丗丛丆专下下丏; //Field offset: 0xA0
	public bool 丄丏三且丄丒丄丟三; //Field offset: 0xA8
	private readonly 丕丂丛与丄丅丞丟丟 下万丂丟丐丝丘丈三; //Field offset: 0xAC
	private DateTime 丂丈丏丂一丕丌丑丌; //Field offset: 0xB8
	private DateTime 丒丟且丁上世丒丐丌; //Field offset: 0xC0
	private List<丁丁专丙丐东与丛丅> 丏东专丄丁东上世丏; //Field offset: 0xC8
	[CompilerGenerated]
	private Action<丕丂丛与丄丅丞丟丟, 业丒上丁丁丁丙丒丅> 丌七丙不丝丏丁丆丙; //Field offset: 0xD0
	private 不且世丂丂丟丏丄丟 丆一万丕业丂丌丂丗; //Field offset: 0xD8
	[CompilerGenerated]
	private string <丁丙一丂不万上丘丅>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private GameEventData <丟丄丌一专东万丆与>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private 丘世业三一且丅丌与 <丁丈上一下丆丂下丒>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private List<上上世丏丟丁丝一三> <七丌一下与丞丆不丑>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private List<上上世丏丟丁丝一三> <丟世丄丞丝丗上三且>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private Action 丛丗东丅上一丛上丛; //Field offset: 0x118
	[CompilerGenerated]
	private Action 丏丄三丛丅丙丐丛丙; //Field offset: 0x120
	[CompilerGenerated]
	private Action 丆与丅丑丕丝丟且丟; //Field offset: 0x128

	private override event Action<丕丂丛与丄丅丞丟丟, 业丒上丁丁丁丙丒丅> 丁下丘丄世丄丛且丅
	{
		private add { } //Length: 186
		private remove { } //Length: 186
	}

	public static event Action 丂专丌七丆丏丆三上
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event Action 丆与丅丑丕丝丟且丟
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal static event Action<Int32> 万业丞丐丐丆上丐丛
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal event Action<丕丂丛与丄丅丞丟丟, 业丒上丁丁丁丙丒丅> 丌七丙不丝丏丁丆丙
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	public event Action 丏丄三丛丅丙丐丛丙
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal static event Action 丐丒丞与上丑丟丘丁
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	public event Action 丛丗东丅上一丛上丛
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal static event Action<GameEventType, 丂七丙丟丛东丄丑丑> 丞下丆专丆万下丆丙
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	private List<丕丗东丑丒专丒丆丛> 丁丒丘丑丅丝丛七丅
	{
		private get { } //Length: 116
	}

	internal long 丂上丑世且下丐丈万
	{
		internal get { } //Length: 171
	}

	private Nullable<DateTime> 丂上丝三上丅七东下
	{
		private get { } //Length: 51
	}

	public string 七丅丏上丑万丝一丐
	{
		 get { } //Length: 2370
	}

	public override DateTime 丄丕世丈丄专丑丁上
	{
		 get { } //Length: 109
	}

	public 上上世丏丟丁丝一三 丅丏丈三丈世丆上丆
	{
		 get { } //Length: 164
		 set { } //Length: 153
	}

	public string 丅东丟万丛丕一丄与
	{
		 get { } //Length: 30
	}

	public Nullable<TimeSpan> 丆丆丅业丘且丑丈万
	{
		 get { } //Length: 325
	}

	public string 丆丘丅丟一丙丒与丈
	{
		 get { } //Length: 499
	}

	public bool 万世业下丑世下业东
	{
		 get { } //Length: 363
	}

	private override int 丈丐丌且丁丂丕丒七
	{
		private get { } //Length: 282
	}

	public bool 三丘丑专东丕七丆丈
	{
		 get { } //Length: 170
	}

	public string 三丛丁丗丅一丗丙东
	{
		 get { } //Length: 3272
	}

	internal int 上丆丛丞丒丐丙丞一
	{
		internal get { } //Length: 155
	}

	private string 丌丁丄丂丌专丈丆万
	{
		private get { } //Length: 78
	}

	public private List<上上世丏丟丁丝一三> 丌上丌丌丝万丂专丟
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public Nullable<TimeSpan> 丌与业丕丗丕万丞世
	{
		 get { } //Length: 325
	}

	public override DateTime 丌丑丘丁丆丄丟丘东
	{
		 get { } //Length: 109
	}

	public internal string 丌东丄且业东丝上专
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	private override 丕丂丛与丄丅丞丟丟 不丅丑丈丒丞丏世三
	{
		private get { } //Length: 8
	}

	public string 不丌丒丛丛丁一三东
	{
		 get { } //Length: 123
	}

	public string 不丏丈丑丞丅丘丑丒
	{
		 get { } //Length: 78
	}

	public bool 丏丛不丑丁丆丈万丄
	{
		 get { } //Length: 22
	}

	public string 丏东一丘丙与万下业
	{
		 get { } //Length: 46
	}

	public bool 丐与一丗丝专丝丟丒
	{
		 get { } //Length: 149
	}

	public override bool 丐业丒与丅丞七七丌
	{
		 get { } //Length: 3
	}

	internal bool 丑丕东丞丙东丟丟丟
	{
		internal get { } //Length: 154
		internal set { } //Length: 36
	}

	internal bool 丒丑丂三下与专丆万
	{
		internal get { } //Length: 31
	}

	public private GameEventData 丒丑三一丗专丒丗与
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public GameEventType 丒丛丗不丛丞万与业
	{
		 get { } //Length: 29
	}

	public List<上上世丏丟丁丝一三> 丒丞丝七丈丑三丁丛
	{
		 get { } //Length: 5
	}

	public List<GameEventRewardData> 丗丝丝丞丐丄且丂丄
	{
		 get { } //Length: 30
	}

	public int 丕丂专丑与世丌万专
	{
		 get { } //Length: 7
	}

	private override bool 丕丄丘丐丕业丙丑东
	{
		private get { } //Length: 7
	}

	public private int 丕丘世丒丐七丏丆丄
	{
		 get { } //Length: 11
		private set { } //Length: 135
	}

	internal Dictionary<String, Object> 丕丟上丆丒丂丒丅丄
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private override int 世丅丝丘下丒丙与丟
	{
		private get { } //Length: 282
	}

	private override List<丁丁专丙丐东与丛丅> 丙丂七丈丕万丒丝丈
	{
		private get { } //Length: 7
	}

	internal long 丙丒七丆丅三丄丙与
	{
		internal get { } //Length: 171
	}

	private override 业丒上丁丁丁丙丒丅 丙丙一丒丘丌丐丌丑
	{
		private get { } //Length: 23
	}

	public 上上世丏丟丁丝一三 丙丛丄丏丕丕丕丗万
	{
		 get { } //Length: 299
	}

	public private 丘世业三一且丅丌与 丙丟丛丅丑丕丗丗丈
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<上上世丏丟丁丝一三> 业七不下丏丞丆与万
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public List<GameCurrencyData> 业丒万万东世下丄与
	{
		 get { } //Length: 30
	}

	public string 东丆东世三丁丈且丆
	{
		 get { } //Length: 643
	}

	public int 东上上丒丂下丌丟丑
	{
		 get { } //Length: 236
	}

	public string 丟三丌丛专且七丙万
	{
		 get { } //Length: 402
	}

	internal 丘丌丑专七专七世丈(丕丂丛与丄丅丞丟丟 丟丝万丏丟丑丈丗业, GameEventData 丗不专下丒丗丞丝丄, DateTime 丘丅丈业丒丛丙丒丕, DateTime 丝丞上丟丅丁丄上丛) { }

	public override void Dispose() { }

	public void Remove() { }

	internal long 一丅丅丒三丝且丛丛() { }

	public Nullable<TimeSpan> 一三七上三与万丒丛() { }

	internal void 一下丗丏丁不七丌丗(int 且丌丑丟丟一世不丙) { }

	[CompilerGenerated]
	internal void 一下丝七丂丌丑东丈(Action<丕丂丛与丄丅丞丟丟, 业丒上丁丁丁丙丒丅> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void 一不丕丗丞万一丄丞(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 一丒世丅丒丈丙下丝(Action<Int32> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void 一丘丌万丒专与且丗(Action 丞丟丟上七丗不下丐) { }

	private void 一业丅丈丁丒三一丈(丛万丏东丑丒丏专丘 且丄丐丄丒丌东丙万) { }

	internal static int 丁丑丂丛丏万丗丈丟(GameEventItemContainer 丅且丗世丕丒丕业丆, GameEventItemContainer 一丆丐丗丈丗丂一与) { }

	public void 丁丙丛丗丞且世丟上(List<GameEventItem> 丌丆东丒万丝业丛丘, int 一丐丈万丆丌丁下且, bool 丐与丈丑与丒丆丗世) { }

	[CompilerGenerated]
	public void 丂一丘三丄丙丘万丘(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丂丅丁世丙丅丐丅丙(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void 七丅一世丞万丛万下(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private bool 七上与丆东丏且丆丂(EventCurrency 丆丅专一丑世丕丞丟) { }

	private void 丄丕丈丑丏丑七丞三() { }

	private override void 丄业丟万丙丟万丈世(Action<丕丂丛与丄丅丞丟丟, 业丒上丁丁丁丙丒丅> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private bool 丅丁丏七三丙丐丅丝(上上世丏丟丁丝一三 且丗丌东丕东丏三丙) { }

	[CompilerGenerated]
	private void 丆丂丄东不万丄东上(丘世业三一且丅丌与 丞丟丟上七丗不下丐) { }

	internal static int 丆丂丈丞七丑与上丅(GameEventItemData 丅且丗世丕丒丕业丆, GameEventItemData 一丆丐丗丈丗丂一与) { }

	internal static string 丆丑丏丐东万丕万万(string 上三丗业丟上丆三丌) { }

	private string 万一丐丈丂丙不不丒() { }

	[CompilerGenerated]
	public GameEventData 万丁丅下三东丈东丗() { }

	[CompilerGenerated]
	internal void 万丂下丈丁不丟丆丆(string 丞丟丟上七丗不下丐) { }

	public GameEventType 万三东世丌丈与丈业() { }

	public string 万丏万丝丈东东下丑() { }

	public override bool 丈三七且与且下与丕() { }

	public string 丈与万丘丄丅丁一不() { }

	[CompilerGenerated]
	public 丘世业三一且丅丌与 丈且丅丁丘丗不东万() { }

	public bool 丈世丅世三丈丒世丑() { }

	internal static void 三七丝丏且丟丄丗丒(string 上三丗业丟上丆三丌) { }

	[CompilerGenerated]
	internal static void 三三丘丂业丆万丏世(Action 丞丟丟上七丗不下丐) { }

	internal static int 三丑丞一不世专东丝(GameEventItemContainer 丅且丗世丕丒丕业丆, GameEventItemContainer 一丆丐丗丈丗丂一与) { }

	public string 三专丟丝丝上丞丂丏() { }

	public 上上世丏丟丁丝一三 三丘上丝丏丂丏不丟() { }

	internal void 三东丆丘丛丟丌与七(bool 丞丟丟上七丗不下丐) { }

	internal void 三丞丈丒丒丂下丟丐(Nullable<Int32> 上七上万丞业丞丟一, Dictionary<String, Object> 丙丞不丂丅丕丘且丁) { }

	private override bool 上与丝丂业业丑不丁() { }

	[CompilerGenerated]
	internal void 上丒丈丕丆丞与丁丗(Action<丕丂丛与丄丅丞丟丟, 业丒上丁丁丁丙丒丅> 丞丟丟上七丗不下丐) { }

	private void 上丒丙丛丐上丕世业() { }

	internal bool 上丕万丘丕且东丄一() { }

	public int 上丕丛业丂丝七丅七() { }

	public List<上上世丏丟丁丝一三> 上丘上丂一专丒丄上() { }

	internal static string 上丙丑且丗专丟三万(string 上三丗业丟上丆三丌) { }

	public void 上丟万与万丆丙丙丄() { }

	public string 下七上丝丒丝万丁丂() { }

	private override int 下丐不丐丈丈丐万丕() { }

	private override int 下丛丗七世丁丂丌丄() { }

	internal bool 丌丂专丟七七丁上丂() { }

	public int 丌万丕丘七与七丝丄() { }

	internal bool 丌与万丈丘一丟专丙() { }

	public override DateTime 丌丒世万丐七丌丄丆() { }

	[CompilerGenerated]
	public void 丌丒丟上上丈丄丑丅(Action 丞丟丟上七丗不下丐) { }

	private void 丌丝与丁东丁专专不(丐专下丐丆丏丄丗丅 丗丑东万丈丐丁丟丂) { }

	[CompilerGenerated]
	private void 不三丌且专丅丟丐丑(GameEventData 丞丟丟上七丗不下丐) { }

	public string 不丒世丈丘丞丑丟丏() { }

	internal void 与丄上丝丈丆丘且上() { }

	internal void 与丑丘丛丌丆业丐丐(丐专下丐丆丏丄丗丅 丗丑东万丈丐丁丟丂) { }

	[CompilerGenerated]
	private void 与专丗丕丙专丏丘丈(List<上上世丏丟丁丝一三> 丞丟丟上七丗不下丐) { }

	public void 与专丞三丛丑上东丑() { }

	[CompilerGenerated]
	public string 与丟丕下万世丁丈丘() { }

	public List<GameEventRewardData> 丏丒一丞下上丙七下() { }

	[CompilerGenerated]
	internal Dictionary<String, Object> 丏专丁丐丙上万世上() { }

	private Nullable<DateTime> 丏丙世丆丏丛东世万() { }

	[CompilerGenerated]
	internal static void 丏东专三丄丅丗三丑(Action<GameEventType, 丂七丙丟丛东丄丑丑> 丞丟丟上七丗不下丐) { }

	private static void 丏丟丐丝万下丏丟且(GameEventItemData 世丅丐丆丘业丂丒丂, IReadOnlyDictionary<Int32, 丂七丙丟丛东丄丑丑> 丙一与丆下上东丁丒, HashSet<GameEventItemData> 丞不丘丅丐丙丆丛不) { }

	public bool 丐且业丞丟丕丈丗丁() { }

	public bool 丐丕且丞丅与丄上万() { }

	[CompilerGenerated]
	public void 丐丙业丒丏万专业专(Action 丞丟丟上七丗不下丐) { }

	internal bool 丐东丏丌一丄丄丈丏(丂七丙丟丛东丄丑丑 丗丞丟业丑丗上丞丛) { }

	public string 丑七世下丒丝丌不丞() { }

	internal long 丑且丛丑丈丐丆丝丒() { }

	private Nullable<DateTime> 丑东上丆丝上且东丟(Nullable<Int64> 世丆与世丌丆专丈东 = null) { }

	public string 丒丆世业丟丅丕与丟(int 丙丂丌丌丑专丁业与 = 1) { }

	public void 丒丒丄丗万丄专世丗() { }

	[IteratorStateMachine(typeof(丈丆七世七丞业上七))]
	private IEnumerator 丒世七丒七万丌且上() { }

	public bool 丒业业丁丝业丒下丘() { }

	public List<GameCurrencyData> 丒丛丞丞丘丐丑丝丙() { }

	internal static int 丒东一七丛丆下三专(GameEventItem 丅且丗世丕丒丕业丆, GameEventItem 一丆丐丗丈丗丂一与) { }

	internal static bool 专丆丁丄业丑丛丈七(string 丞东丙丄丑丈专丝丆) { }

	internal int 专三东世丕丄下上丏() { }

	private static bool 专丐丏丝上七丘丝七(GameEventChestData 丗不专下丒丗丞丝丄) { }

	internal static string 专专丕丁丟丆三丝世(int 丙丂丌丌丑专丁业与 = 1) { }

	private override 业丒上丁丁丁丙丒丅 专丛丗丗一丅业业万() { }

	public 上上世丏丟丁丝一三 专东丏上丙丕丐世丄() { }

	internal bool 专丟丞万东丗丏与丏(Nullable<Int64> 世丆与世丌丆专丈东 = null) { }

	public string 丗丅丂七丂丈丛专与() { }

	private override List<丁丁专丙丐东与丛丅> 丗丅专一丌丝丌丐且() { }

	private static void 丗丌丗一专万丈专丈(int 上三丗业丟上丆三丌, bool 丙万丆丘丈下丂丕丗) { }

	private override void 丗丌丞丙业世丕专丈(Action<丕丂丛与丄丅丞丟丟, 业丒上丁丁丁丙丒丅> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public List<上上世丏丟丁丝一三> 丗丑丝丒丑东一下上() { }

	private List<GameEventItemContainer> 丗丕业东丂七业丁丄(上上世丏丟丁丝一三 丏丆一丌专丁丙东丞, int 丒丞且且丛万且丞丆) { }

	public string 且丂丛丌丒与丈丛一(int 万万丈丒七丆上丐丕) { }

	private static void 且丆丂七一丁丘丏丟(GameEventItemData 世丅丐丆丘业丂丒丂, 丂七丙丟丛东丄丑丑 七丈七万丐与世且丄) { }

	[CompilerGenerated]
	private void 且丈丒丄不丘万丑丏(List<上上世丏丟丁丝一三> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 且丏丐丞丄下丌下七(Action<GameEventType, 丂七丙丟丛东丄丑丑> 丞丟丟上七丗不下丐) { }

	internal 且三丐下业世丈丛丕 且且与上丞丕且三一(bool 丐与丈丑与丒丆丗世, int 一丐丈万丆丌丁下且) { }

	private void 丕丁丄七东丛东三丒() { }

	public void 丕七世东丌上不专不(GameEventData 丗不专下丒丗丞丝丄, DateTime 丘丅丈业丒丛丙丒丕, DateTime 丝丞上丟丅丁丄上丛) { }

	public void 丕丌三世丘世丗丘丁(Nullable<Boolean> 丑丛与与丌丏与世东 = null) { }

	[CompilerGenerated]
	public static void 丕丐丐丗三丈丄与丌(Action 丞丟丟上七丗不下丐) { }

	public int 丕丑且丂丟专与丑业() { }

	public int 丕丕丂丌丅丐一三丈(上上世丏丟丁丝一三 丏丆一丌专丁丙东丞) { }

	[CompilerGenerated]
	private void 丕世丄丈丙丟丝世世(Dictionary<String, Object> 丞丟丟上七丗不下丐) { }

	private void 丕业丁且丏丂丆丄丑(七一东丅丛丞东不丙 且丄丐丄丒丌东丙万) { }

	internal bool 丕东专世且三丞丛丏(Nullable<Int64> 世丆与世丌丆专丈东 = null) { }

	private override 不且世丂丂丟丏丄丟 丕丟万丒丕丞与丆万(专丟丝且丅东丈一丂 东丗丛丑丟丆丂丌丗) { }

	private void 世丅丁万丟丅业专不(int 丞丟丟上七丗不下丐) { }

	private static bool 丘丏七丘业世上不一(int 上三丗业丟上丆三丌) { }

	private override 丕丂丛与丄丅丞丟丟 丘世且丄世丅东丁下() { }

	private static int 丘丘丄丌丌丛丂专丘(string 丞东丙丄丑丈专丝丆) { }

	private static void 丘丙与世丙丗丕丟万(GameEventItemData 世丅丐丆丘业丂丒丂, string 七丅丄丄丂丛丄丒丛, ref List<丕丘丁丑丟丒且东丅>& 丙丙专三专世世三丌, ref List<GameEventItemData>& 丄丙丒丙丁万且与丒, HashSet<GameEventItemData> 丘业丝丌上下专业丂) { }

	internal static string 丙丅丟不丑三丌丆七(string 专丞丂丐七丅丕丄上) { }

	public Nullable<TimeSpan> 丙丐且丝上世丐万丕() { }

	internal GameEventRewardData 业一丗丟丂专丛丕三(业与东丞七丛万且丝 与下丝专丒上丅业丙) { }

	[CompilerGenerated]
	internal static void 业丂且一丏一世专下(Action<Int32> 丞丟丟上七丗不下丐) { }

	private bool 业下丛与丁丆丗丌丆() { }

	public bool 业丛丝丈丛且丈丛世(GameEventItem 世丅丐丆丘业丂丒丂, bool 丐与丈丑与丒丆丗世, bool 丂丙不七丂七下丗万 = true) { }

	private List<丕丗东丑丒专丒丆丛> 丛丂丙丕三且丌下丁() { }

	private void 丛丈丅丏丘丑七丆丆(InappRememberedBonus 丈丏丁万世与上丁丁) { }

	public bool 丛三丄下丝七丝丙上(上上世丏丟丁丝一三 丏丆一丌专丁丙东丞, bool 七万丙丏世三丂丄且, bool 七丂丟下一世丐东下, List<丗丟丈万丒丝丙丐丅> 下丈丘丆一世且丝一, out GameEventItem 世丅丐丆丘业丂丒丂, out GameEventItemContainer 丐一业东丐丝丅三丝) { }

	private void 丛下丏七万丞业业丈(int 丏丛七专三丕丆世一) { }

	[CompilerGenerated]
	public static void 丛丏丗万丘上丕丞且(Action 丞丟丟上七丗不下丐) { }

	public string 丛世业丒丏丏丟万上() { }

	public string 丛丝丂丕七丛丝丐专() { }

	private List<丁丁专丙丐东与丛丅> 丛丝不丗丐一万不丝() { }

	internal static int 东丒丟丑下一东丈上(DroppedItemData 丅且丗世丕丒丕业丆, DroppedItemData 一丆丐丗丈丗丂一与) { }

	internal bool 丝丈一与专七丗专下(DateTime 一一丘业东三三丁万) { }

	[CompilerGenerated]
	public List<上上世丏丟丁丝一三> 丝丙丝丒丙丛丒业丝() { }

	public void 丝丛东世丏上下不一(上上世丏丟丁丝一三 丞丟丟上七丗不下丐) { }

	public override DateTime 丞专丌业与一丏丏与() { }

}
