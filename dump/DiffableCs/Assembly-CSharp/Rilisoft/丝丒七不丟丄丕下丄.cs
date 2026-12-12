namespace Rilisoft;

public class 丝丒七不丟丄丕下丄 : 丏丝丏丛丙丆丏丛上, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<丛万丕专下七丅丛丈, 一丄与三一世丁世丝> <>9__251_0; //Field offset: 0x8
		public static Func<业东业且丅丆三世丛, Boolean> <>9__324_0; //Field offset: 0x10
		public static Func<丙丁丁丗丌丗丁丘丝, Boolean> <>9__336_0; //Field offset: 0x18
		public static Func<GameEventChestData, IEnumerable`1<GameEventItemContainerData>> <>9__393_0; //Field offset: 0x20
		public static Func<GameEventItemContainerData, IEnumerable`1<GameEventItemData>> <>9__393_1; //Field offset: 0x28
		public static Func<GameEventItemData, Boolean> <>9__393_2; //Field offset: 0x30
		public static Func<GameEventItemData, 不丟丄三丞丑丛丏丘> <>9__393_3; //Field offset: 0x38
		public static Predicate<丙丁丁丗丌丗丁丘丝> <>9__400_0; //Field offset: 0x40
		public static Func<丙丁丁丗丌丗丁丘丝, Int32> <>9__403_0; //Field offset: 0x48
		public static Func<丙丁丁丗丌丗丁丘丝, Boolean> <>9__403_1; //Field offset: 0x50
		public static Func<丙丁丁丗丌丗丁丘丝, Int32> <>9__404_0; //Field offset: 0x58
		public static Func<丙丁丁丗丌丗丁丘丝, Boolean> <>9__404_3; //Field offset: 0x60
		public static Func<丙丁丁丗丌丗丁丘丝, Boolean> <>9__404_1; //Field offset: 0x68
		public static Func<丙丁丁丗丌丗丁丘丝, Int32> <>9__404_2; //Field offset: 0x70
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

		internal bool 丁丅下不且丐丗三丒(GameEventItemData i) { }

		internal void 丂丅丂下七丐不丕丆(丛万丕专下七丅丛丈 <p0>, 一丄与三一世丁世丝 <p1>) { }

		internal int 丂下且且专丙丄万世(丙丁丁丗丌丗丁丘丝 c) { }

		internal int 丄丝丌丒上丒丐业万(GameCurrencyData c) { }

		internal bool 丆不丏不丗七一与且(丙丁丁丗丌丗丁丘丝 c) { }

		internal float 丈丕丞丅专丗丞丒不(GameEventItemContainer container) { }

		internal bool 丈丘世丙丐丌专不且(GameEventItemContainer c) { }

		internal bool 上上丝上上下丌不丁(GameEventItemContainer container) { }

		internal int 丌三丟丕七丘东专丝(丙丁丁丗丌丗丁丘丝 c) { }

		internal bool 不上丑东丑专丌世丞(丙丁丁丗丌丗丁丘丝 c) { }

		internal 不丟丄三丞丑丛丏丘 丏上丈丏东专丒丝丘(GameEventItemData i) { }

		internal bool 丏丟丘丑丏丞世丄丘(丙丁丁丗丌丗丁丘丝 chest) { }

		internal bool 丗丏不三丙丈丑丒丑(丙丁丁丗丌丗丁丘丝 c) { }

		internal bool 丕丄专世三与丑上三(业东业且丅丆三世丛 t) { }

		internal bool 丕不丈与丐上丆丂丆(丙丁丁丗丌丗丁丘丝 c) { }

		internal bool 丘丙丑世丝丄丛丆下(GameEventItemContainer c) { }

		internal bool 丙东业丁且业三丄丙(GameEventItemContainer c) { }

		internal IEnumerable<GameEventItemContainerData> 业业丏上丑丄丈丟丄(GameEventChestData c) { }

		internal bool 东丌专丁丑一丟专上(GameEventItemContainer c) { }

		internal IEnumerable<GameEventItemData> 东丞丛丐丂上丙专丛(GameEventItemContainerData ic) { }

		internal bool 东丟丗专不丅丅上上(GameEventItemContainer container) { }

		internal int 丟世万丞丒且丕丞与(丙丁丁丗丌丗丁丘丝 c) { }

	}

	internal class FreeSpin : ISerializationCallbackReceiver
	{
		internal enum 与丐丙丟上一丙丌丌 : int
		{
			Simple = 0,
			Award = 10,
		}

		[SerializeField]
		private int _spinsCount; //Field offset: 0x10
		[SerializeField]
		public int ChestId; //Field offset: 0x14
		private 丑丑丗丂丝丗丕三专 SpinsCountSalted; //Field offset: 0x18
		[SerializeField]
		public 与丐丙丟上一丙丌丌 Type; //Field offset: 0x20

		public int SpinsCount
		{
			 get { } //Length: 11
			 set { } //Length: 69
		}

		public FreeSpin() { }

		public int get_SpinsCount() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

		public void set_SpinsCount(int 丞丟丙丅下万丒丙七) { }

		public static List<FreeSpin> 丌丞专业丙丙丐丟万(List<Object> 丂丑万丆专丐丆丅七) { }

		public static FreeSpin 丏丑不下丂丂丌不万(Dictionary<String, Object> 与丒三东丅丐丈东丕) { }

		public Dictionary<String, Object> 丑业七丘丁丅七丑且() { }

		public static List<Object> 丕丒丘丂丈丁丂上丟(List<FreeSpin> 下丐专丆丂一与丛丆) { }

	}

	[CompilerGenerated]
	private sealed class 丆万丈丕业万丈专丌
	{
		public GameEventItemData c; //Field offset: 0x10

		public 丆万丈丕业万丈专丌() { }

		internal void 业一与丏丗丘丞丆丟(上丕丂业丈丐七丆上 v) { }

	}

	[CompilerGenerated]
	private sealed class 丆丛三丏万丏丏丒丙
	{
		public EventCurrency actualBonus; //Field offset: 0x10

		public 丆丛三丏万丏丏丒丙() { }

		internal bool 丂丑丙丟世业丙丈东(GameCurrencyData p) { }

	}

	[CompilerGenerated]
	private sealed class 三丝丏丑七东下东世
	{
		public 与丁东一丛丕不丄丞 gameMode; //Field offset: 0x10

		public 三丝丏丑七东下东世() { }

		internal bool 丅上一业丆丂世丗丝(GameEventRewardData r) { }

	}

	[CompilerGenerated]
	private sealed class 与丌丏上且丆丄丂丟
	{
		public 且丄丅丑丟丂一丅丆 tmpDroppedItem; //Field offset: 0x10
		public Predicate<GameEventItem> <>9__6; //Field offset: 0x18

		public 与丌丏上且丆丄丂丟() { }

		internal bool 一丂专万业丄三上世(GameEventItem it) { }

		internal bool 上丒丙丈丞丙丅丞丁(GameEventItemContainer container) { }

	}

	[CompilerGenerated]
	private sealed class 丑丅丛七下专三专东
	{
		public GameEventItemData lr; //Field offset: 0x10

		public 丑丅丛七下专三专东() { }

		internal void 丆丅丆丄丌丂丌丝丂(上丕丂业丈丐七丆上 v) { }

	}

	[CompilerGenerated]
	private sealed class 丑丆丞丑上且业专上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丝丒七不丟丄丕下丄 <>4__this; //Field offset: 0x20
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
		public 丑丆丞丑上且业专上(int <>1__state) { }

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
	private sealed class 丕丅三丆东丟下丆丛
	{
		public GameEventItem item; //Field offset: 0x10

		public 丕丅三丆东丟下丆丛() { }

		internal bool 丆世不丅丁丏丐丁三(GameEventItemContainer c) { }

		internal bool 丙丛且且不与上丆丁(丙丁丁丗丌丗丁丘丝 c) { }

	}

	[CompilerGenerated]
	private sealed class 丘丑七丆丅丈不丕丗
	{
		public 丙丁丁丗丌丗丁丘丝 chest; //Field offset: 0x10

		public 丘丑七丆丅丈不丕丗() { }

		internal bool 丞与且专丒丁业专丕(GameEventChestData c) { }

	}

	[CompilerGenerated]
	private sealed class 丙丞不专下且丁七丛
	{
		public int chestId; //Field offset: 0x10
		public Func<丙丁丁丗丌丗丁丘丝, Boolean> <>9__0; //Field offset: 0x18

		public 丙丞不专下且丁七丛() { }

		internal bool 丁丅三丝一下专丁丏(丙丁丁丗丌丗丁丘丝 c) { }

		internal bool 丝丒丙万三下专世丞(丙丁丁丗丌丗丁丘丝 ch) { }

	}

	[CompilerGenerated]
	private sealed class 丝业丙下丆三丗丐丕
	{
		public GameEventChestData chestData; //Field offset: 0x10

		public 丝业丙下丆三丗丐丕() { }

		internal bool 丕丒丂丏一丝上丄万(丙丁丁丗丌丗丁丘丝 c) { }

		internal bool 业丛丑丝上丅业丏丁(丙丁丁丗丌丗丁丘丝 c) { }

	}

	[CompilerGenerated]
	private static Action<Int32> 丟丛丗丛丄丑丑丂丙; //Field offset: 0x0
	internal const string 丈丛丄丙丐丘丟丒丗; //Field offset: 0x0
	internal const string 与丂丛丗世丛丛丄丏; //Field offset: 0x0
	internal const string 不丁丗丐丆丏一不七; //Field offset: 0x0
	internal const string 丑丒与丝丐丆丕丕上; //Field offset: 0x0
	internal const string 万丁且世丂专业不丐; //Field offset: 0x0
	internal const string 丁丑上丑丞丏丏丗丄; //Field offset: 0x0
	internal const string 丄丈丑丌万上上专丅; //Field offset: 0x0
	internal const string 丘丘一丕丁东丁丅三; //Field offset: 0x0
	internal const string 丌与上万丞东丒且丄; //Field offset: 0x0
	internal const string 丌丕业世丑丂丆七七; //Field offset: 0x0
	internal const string 丅丄丌三丂一丝丟丏; //Field offset: 0x0
	internal const string 上丘丆丞丄丂一东丕; //Field offset: 0x0
	internal const string 丄丞丌丑丄丄世丈且; //Field offset: 0x0
	internal const string 且丞丛丌丗丆丞丌丏; //Field offset: 0x0
	internal const string 丕丌丛丕丆丛丌丞丑; //Field offset: 0x0
	internal const string 且不与丘东业万丏与; //Field offset: 0x0
	internal const string 丟丟不丁丂丁东七与; //Field offset: 0x0
	internal const string 丛丙丂丐万丈与丕下; //Field offset: 0x0
	internal const string 丛东且不且丛且丙丘; //Field offset: 0x0
	internal const string 丑丝丟万丏与三丙三; //Field offset: 0x0
	internal const string 丈万上东东丞丙三丛; //Field offset: 0x0
	internal const string 丗且丙丆丂不丞丅上; //Field offset: 0x0
	internal const string 三一且丛一丞丟专丆; //Field offset: 0x0
	internal const string 丐丘丂丝与丝上丈丈; //Field offset: 0x0
	internal const string 丗下丝且丄七专丌下; //Field offset: 0x0
	internal const string 七万丞丑丗丛不且丂; //Field offset: 0x0
	internal const string 丈丌丐丐七丝丑三丒; //Field offset: 0x0
	internal const string 丙丒上丕丂丝丒下专; //Field offset: 0x0
	internal const string 丕丐丞一七丞丑一丕; //Field offset: 0x0
	internal const string 丌东业丈七丐丁丌丈; //Field offset: 0x0
	internal const string 不丌丙丆丛丕世专丈; //Field offset: 0x0
	internal const string 丟丟丐万三丞且丛与; //Field offset: 0x0
	internal const string 丑丐丗万与不丞丐东; //Field offset: 0x0
	internal const string 业丞丝丞上丆万世丏; //Field offset: 0x0
	internal const string 上丌世丟专丆丟丒丈; //Field offset: 0x0
	internal const string 七丌不丂丒三丟丗丞; //Field offset: 0x0
	internal const string 下丘丞世与丘丘三丘; //Field offset: 0x0
	internal const string 东丁丂东丄三世业世; //Field offset: 0x0
	internal const string 不丛专丕丂丒丐丑世; //Field offset: 0x0
	internal const string 丏东业东丆丝丏丌丌; //Field offset: 0x0
	internal const string 丟丕东一丐且三丅且; //Field offset: 0x0
	internal const string 丕丞业且丈丒丅丌丘; //Field offset: 0x0
	internal const string 丏丙丕丄丟丒丁三三; //Field offset: 0x0
	internal const string 丂丟专丞丝七世丑世; //Field offset: 0x0
	internal const string 丄丄不丙丄丌丞一丁; //Field offset: 0x0
	internal const string 三丐一丄丝丛世丛丄; //Field offset: 0x0
	internal const string 丟丏万丄丂世丙丏丝; //Field offset: 0x0
	internal const string 丌丂丙上丁下丂不丝; //Field offset: 0x0
	internal const string 丑上世世一丐不且丑; //Field offset: 0x0
	internal const string 丙世丆不丌丞业丙丛; //Field offset: 0x0
	internal const string 丁丗丗业七丝丈丈一; //Field offset: 0x0
	internal const string 丐七东与丕与丟万上; //Field offset: 0x0
	internal const string 世丙丁丟三丙丈丐万; //Field offset: 0x0
	internal const string 丒丁丟丁且与不上丝; //Field offset: 0x0
	internal const string 丏世丌下东一丂丝丗; //Field offset: 0x0
	internal const string 丐万丌丘东丏丂三一; //Field offset: 0x0
	internal const string 丈丌丝丌丙上业专丏; //Field offset: 0x0
	internal const string 丐不专三万丛丏丐丑; //Field offset: 0x0
	internal const string 专丞丞下东丟丄与万; //Field offset: 0x0
	internal const string 丘丂且丙专丌丑丝东; //Field offset: 0x0
	internal const string 丏丏丄丅丈万丅上世; //Field offset: 0x0
	internal const string 不上丐世丝丈丁丏与; //Field offset: 0x0
	internal const string 丑丏不与丞丝丙丙丗; //Field offset: 0x0
	internal const string 三丗丗专业丌丏丏下; //Field offset: 0x0
	internal const string 一丝丏东丟不丗丟东; //Field offset: 0x0
	internal const string 且丙业万东丙丒丒丞; //Field offset: 0x0
	internal const string 世丟东东丑丟丒丒三; //Field offset: 0x0
	internal const string 丝丅丙丂丞业且万丝; //Field offset: 0x0
	internal const string 世丆与丒丂东丆丗丈; //Field offset: 0x0
	internal const string 丆丁丞丝世世丗丆丑; //Field offset: 0x0
	internal const string 丁丑丕丗丌丗丘下丒; //Field offset: 0x0
	internal const string 丕丒世下不与丑不世; //Field offset: 0x0
	internal const string 丐上下丞丞与丁一丕; //Field offset: 0x0
	internal const string 丗丞丑世下丅丛丝一; //Field offset: 0x0
	internal const string 丘丆丝丏上万丑三与; //Field offset: 0x0
	internal const string 丙丈七丕丞丘丅一且; //Field offset: 0x0
	internal const string 下丝丙丆世丅丐不丞; //Field offset: 0x0
	internal const string 丐不专丅丏上丝丞业; //Field offset: 0x0
	public const string 丌世丁丁专丌不丈丑; //Field offset: 0x0
	internal const int 世上专不专业丙丑丑; //Field offset: 0x0
	internal const string 丑丄一世丏丞不下丂; //Field offset: 0x0
	internal const string 一丁丟与丂丛丗丁业; //Field offset: 0x0
	internal const string 丐丅丄丁丘丑万下与; //Field offset: 0x0
	internal const string 丆丝万丄东下丘丝上; //Field offset: 0x0
	internal const string 丕丌丛东丈丁丐丆丈; //Field offset: 0x0
	internal const string 丁丕三万丟丄丙上丆; //Field offset: 0x0
	internal const string 丁丞丌丟丅丛万丐丁; //Field offset: 0x0
	internal const string 丒与丘东丟丑不丕丌; //Field offset: 0x0
	internal const string 丄三丐丄丕业上丛不; //Field offset: 0x0
	internal const string 业丑丟丗三丏丘且丈; //Field offset: 0x0
	internal const string 丝丄一丞丙丄七丞世; //Field offset: 0x0
	internal const string 上丝上下丟丟丛下丗; //Field offset: 0x0
	internal const string 丑与丞一丑且丙丄丏; //Field offset: 0x0
	internal const string 不丏丕上专丁且丞丕; //Field offset: 0x0
	internal const string 丗丂丈上丅丟丛丐丟; //Field offset: 0x0
	internal const string 丞丞一丗丌丐丅专世; //Field offset: 0x0
	internal const string 不且丙东与下一专业; //Field offset: 0x0
	internal const string 丒丐丟万七丏业业丒; //Field offset: 0x0
	internal const string 丞业丌丙丞且万下丐; //Field offset: 0x0
	internal const string 丝丏下丄万丞且丝丞; //Field offset: 0x0
	internal const string 丗丌一三不丙丄丝世; //Field offset: 0x0
	internal const string 三丌丁丛丏丐丘七丞; //Field offset: 0x0
	internal const string 三万丙丅丘丅丟丟丞; //Field offset: 0x0
	internal const string 丌万丅丒东丛上丝丒; //Field offset: 0x0
	internal const string 丏三丁上下三业丒丝; //Field offset: 0x0
	internal const string 一丒不丞丟专丑下上; //Field offset: 0x0
	internal const string 三丅一七丛丒丂下丅; //Field offset: 0x0
	internal const string 与丂丞丄丑世丆丕一; //Field offset: 0x0
	internal const string 丑丗丛丘丛丝七丙丄; //Field offset: 0x0
	internal const string 丒丌丌丗丗业上三七; //Field offset: 0x0
	internal const string 丄一丞丒丌丛上丄一; //Field offset: 0x0
	internal const string 下丆丙东丕专丟丏世; //Field offset: 0x0
	internal const string 丙丁丝丄丙上丏丟丐; //Field offset: 0x0
	internal const string 丒丒丌丅万丒丛丛且; //Field offset: 0x0
	internal const string 下下万丒万世丒丝丄; //Field offset: 0x0
	internal const string 丄上世丄世下专业丌; //Field offset: 0x0
	internal const string 专丁下丙丒丟且下业; //Field offset: 0x0
	internal const string 与丒三丈东丄东丒丈; //Field offset: 0x0
	internal const string 丗丅丙世丙东丂丙丟; //Field offset: 0x0
	internal const string 七丄丐丝专丈且丌与; //Field offset: 0x0
	internal const string 丅丌丘上丏东一丌丄; //Field offset: 0x0
	internal const string 七且专丟业三世丅丐; //Field offset: 0x0
	internal const string 专丅丞且业丛世不三; //Field offset: 0x0
	internal const string 丑丈丞与丛丁七丂丙; //Field offset: 0x0
	internal const string 三丘万七丌丈业与丄; //Field offset: 0x0
	internal const string 万世东丅且且世丁丏; //Field offset: 0x0
	internal const string 且丘丐业丒不丅丏丗; //Field offset: 0x0
	internal const string 专丄丆丛丄丏一万丝; //Field offset: 0x0
	internal const string 丕丞不丞丞丈东丘上; //Field offset: 0x0
	internal const string 丄东丈丄丄业丕丒七; //Field offset: 0x0
	internal const string 丄丘七丕万丅丞上万; //Field offset: 0x0
	internal const string 与丏丛丙业丐丏万丟; //Field offset: 0x0
	internal const string 上且丝丌丕专丆七丑; //Field offset: 0x0
	internal const string 丅丁丅丁专万丅业丐; //Field offset: 0x0
	internal const string 丑丂丕丈丏一专丞业; //Field offset: 0x0
	internal const string 丏丞丟丗不丙三丞与; //Field offset: 0x0
	internal const string 丂丙专万丙东下下且; //Field offset: 0x0
	internal const string 丄丈丕丛万不丁丄不; //Field offset: 0x0
	internal const string 且三丟丗丗丈丟丑丅; //Field offset: 0x0
	internal const string 一不与丐丅丆上下东; //Field offset: 0x0
	internal const string 丏丛世丝专丆丟一七; //Field offset: 0x0
	internal const string 业丘丈丕丈丕丐丐丙; //Field offset: 0x0
	internal const string 业丘上丛丘丑丝业世; //Field offset: 0x0
	internal const string 丏丂丗丝丌丘三丒丁; //Field offset: 0x0
	internal const string 丂业东丅丆且丁丗丘; //Field offset: 0x0
	internal const string 不丆三丆丕丗丌丒与; //Field offset: 0x0
	internal const string 丒丗丛丅七丄世丁丙; //Field offset: 0x0
	internal const string 丝丞三丛丁丆三丙丞; //Field offset: 0x0
	internal const string 与一丏丘丂丁丙丑丂; //Field offset: 0x0
	internal const string 丏丆业丆丈丅与丗上; //Field offset: 0x0
	internal const string 丒且丗一世万丏丙丏; //Field offset: 0x0
	internal const string 丕丄丛上丂且丂丘丝; //Field offset: 0x0
	internal const string 丄丂丝丅不三丆专东; //Field offset: 0x0
	internal const string 且丆下丌丆丄万丈丝; //Field offset: 0x0
	internal const string 丒丅丑丌与业专丛且; //Field offset: 0x0
	internal const string 丏丌万不丏丄万丑丗; //Field offset: 0x0
	internal const string 丟丐专丗丕丁丞丛丕; //Field offset: 0x0
	internal const string 东万丏丐丏丕丕下丈; //Field offset: 0x0
	internal const string 丌丑丆与丙上丌丌三; //Field offset: 0x0
	internal const string 丅上丘专丐丛丙不丙; //Field offset: 0x0
	internal const string 丛丑丄丒丝丅世丝万; //Field offset: 0x0
	internal const string 东丅丏不丌七三下丞; //Field offset: 0x0
	internal const string 万丕丏东丑不专且七; //Field offset: 0x0
	internal const string 一丈丏丟不丕丞丆丁; //Field offset: 0x0
	internal const string 丞与上丑丏丛丄与丞; //Field offset: 0x0
	internal const string 下丐丅丑丒世丟丛万; //Field offset: 0x0
	internal const string 七丏东丏不世一丞丞; //Field offset: 0x0
	internal const string 丂丏丕一一丏七专不; //Field offset: 0x0
	internal const string 丈世丅丐东业一世丏; //Field offset: 0x0
	internal const string 世上丘业丗一东丘丂; //Field offset: 0x0
	internal const string 丒万丐丄万七丄丟世; //Field offset: 0x0
	internal const string 且丗丛丏丝一上丘丅; //Field offset: 0x0
	internal const string 丈丒专东丛七七丞且; //Field offset: 0x0
	internal const string 丄一丂且世业丄丆丌; //Field offset: 0x0
	internal const string 丒丏丞丝丐一不丑三; //Field offset: 0x0
	internal const string 丄东上丈丗丐丗丞七; //Field offset: 0x0
	internal const string 丌下专丘上丑万丟三; //Field offset: 0x0
	internal const string 丆丙丈丞丗丅万下一; //Field offset: 0x0
	internal const string 万丘丟丝世丛丏丞丝; //Field offset: 0x0
	internal const string 丕且丟下不丐上专东; //Field offset: 0x0
	internal const string 东丙一丂上丘三且丏; //Field offset: 0x0
	internal const string 世丛丄丛三丑丛三丘; //Field offset: 0x0
	internal const string 三丘一下丏下丗丘专; //Field offset: 0x0
	internal const string 不丌丑世东丝丅丄丏; //Field offset: 0x0
	internal const string 三东丙业丌丏东丁丕; //Field offset: 0x0
	internal const string 丛丑且东丆丐丏与丆; //Field offset: 0x0
	internal const string 丛且丅丝丕下丝不丒; //Field offset: 0x0
	internal const string 丒丕丆丝丅丒丒下丈; //Field offset: 0x0
	internal const string 不专下丆丈三丅丌丌; //Field offset: 0x0
	internal const string 丐丐东三与丘丄丕不; //Field offset: 0x0
	internal const string 不世一丌丈丒万一丙; //Field offset: 0x0
	internal const string 丈与丆丄一三丛丆丕; //Field offset: 0x0
	internal const string 丛万丁不丗东万丆丗; //Field offset: 0x0
	internal const string 丘丌七下不一下丞与; //Field offset: 0x0
	internal const string 七丙世丏丏东丐丈丄; //Field offset: 0x0
	internal const string 七丛丗丗丑且丐丕一; //Field offset: 0x0
	internal const string 丛与丞三三丙丞专丏; //Field offset: 0x0
	internal const string 不业一丈丘丗丑不丞; //Field offset: 0x0
	internal const string 业上丅且丆丒丗丑七; //Field offset: 0x0
	internal const string 丙丝丐丅丈丌下丈与; //Field offset: 0x0
	internal const string 七三丅世上丆丏七丞; //Field offset: 0x0
	internal const string 丛丛丗丐丐上丐丟东; //Field offset: 0x0
	internal const string 业丑丈丐不丞不万丏; //Field offset: 0x0
	internal const string 丆三不七丘丕上丗专; //Field offset: 0x0
	internal const string 丅万丁三丕七业业丟; //Field offset: 0x0
	internal const string 且丁且丄一丘丈丛丟; //Field offset: 0x0
	internal const string 且丙丝丌丌万丐不丙; //Field offset: 0x0
	internal const string 丛丛丙丏丈七丐且丙; //Field offset: 0x0
	internal const string 丈专丗丕丏丁丛丅下; //Field offset: 0x0
	internal const string 丟丕业一丒丂七丕三; //Field offset: 0x0
	internal const string 丌不丛下世丄不万丏; //Field offset: 0x0
	internal const string 丙丐丂不一与专丏与; //Field offset: 0x0
	internal const string 丆丁丅且丗丄丁丁丒; //Field offset: 0x0
	internal const string 一世丘下丏下丞东上; //Field offset: 0x0
	internal const string 不一业丝丁万丄丑上; //Field offset: 0x0
	internal const string 丅万东丆世丘专丅且; //Field offset: 0x0
	internal const string 世丂丗丘丈丛丆万丝; //Field offset: 0x0
	internal const string 丏丕业丅丐丐上下东; //Field offset: 0x0
	internal const string 丄丆丘丄世业丈丌不; //Field offset: 0x0
	internal const string 丛下三世丏丒丟丝世; //Field offset: 0x0
	internal const string 丁下丁丑世万专下丂; //Field offset: 0x0
	internal const string 业丘下丏丂三与丏世; //Field offset: 0x0
	internal const string 世且丈一七丙丒丌丄; //Field offset: 0x0
	public static Action<GameEventType, 丙丁丁丗丌丗丁丘丝, Int32> 丁世东丏东丌一丞丞; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 世丕丆且丅丑丁丈东; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<GameEventType, 上丕丂业丈丐七丆上> 不丅与与丗七下丅下; //Field offset: 0x18
	[CompilerGenerated]
	private static Action 上一丙一丞丙丘万丞; //Field offset: 0x20
	private 丑丑丗丂丝丗丕三专 三丁下丁丐丕丞丌丅; //Field offset: 0x10
	[CompilerGenerated]
	private Dictionary<String, Object> <三丘丌不丟丝丛丞丝>k__BackingField; //Field offset: 0x18
	private List<业东业且丅丆三世丛> 丏专丗丙一专一丙丟; //Field offset: 0x20
	private List<丙丁丁丗丌丗丁丘丝> 丗丟丑丗丟丘丄丈丘; //Field offset: 0x28
	private List<丙丁丁丗丌丗丁丘丝> 丑东丁专丂丙与上丞; //Field offset: 0x30
	public string 丞丗一万丅丁丌丄丞; //Field offset: 0x38
	private string 万丒丁丌丑丂丆专丟; //Field offset: 0x40
	private string 丒一丆丒丗丄下丄丏; //Field offset: 0x48
	private string 丟三三丌万丈东丞丗; //Field offset: 0x50
	private 丝世万专不且丑七丕 丒丞丈专丏丌下上丁; //Field offset: 0x58
	private 丝世万专不且丑七丕 丘丙丂丗丁丙业业丗; //Field offset: 0x60
	private 丝世万专不且丑七丕 丟丘一丏丕丟三丈且; //Field offset: 0x68
	private 丝世万专不且丑七丕 丐上三且万丏丌不丅; //Field offset: 0x70
	private float 与丕不与丕万三万一; //Field offset: 0x78
	private string 丁丄丗丕专丗一业丘; //Field offset: 0x80
	private Nullable<DateTime> 世不丙丘不丒丁上丑; //Field offset: 0x88
	private int 丘丈不丞丈丁且丙七; //Field offset: 0x98
	private Coroutine 世丟不丈且丆万七丞; //Field offset: 0xA0
	public bool 丟丆丄不业一丑丆丌; //Field offset: 0xA8
	private readonly 丛万丕专下七丅丛丈 下丕丆三丅丁丝丄丘; //Field offset: 0xAC
	private DateTime 七丑丑丒丗丒丟丙下; //Field offset: 0xB8
	private DateTime 一且七业丑业丁丞一; //Field offset: 0xC0
	private List<不丟丄三丞丑丛丏丘> 上丙下丏丝丛丝且丙; //Field offset: 0xC8
	[CompilerGenerated]
	private Action<丛万丕专下七丅丛丈, 一丄与三一世丁世丝> 丏丐丝丐丞丙丌丑上; //Field offset: 0xD0
	private 丝丌丟丝丌七丑一丈 丟丏丄丁且三丕丝丅; //Field offset: 0xD8
	[CompilerGenerated]
	private string <万丂丄下上上丙丘下>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private GameEventData <丄丏丂丕丛丒一不丄>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private 三丂东丂丏丄丂上上 <丙丕丞丁丞丁丞不一>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private List<丙丁丁丗丌丗丁丘丝> <丁丕上丂世丄丙丌丕>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private List<丙丁丁丗丌丗丁丘丝> <下丝丁丁且东且丌丛>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private Action 丌世专下且一专下丄; //Field offset: 0x118
	[CompilerGenerated]
	private Action 三丟万三七丕丘下丛; //Field offset: 0x120
	[CompilerGenerated]
	private Action 丘丏上丛丒丆丆丌与; //Field offset: 0x128

	public event Action 三丟万三七丕丘下丛
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal static event Action 上一丙一丞丙丘万丞
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	public event Action 丌世专下且一专下丄
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal static event Action<GameEventType, 上丕丂业丈丐七丆上> 不丅与与丗七下丅下
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal event Action<丛万丕专下七丅丛丈, 一丄与三一世丁世丝> 丏丐丝丐丞丙丌丑上
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	public static event Action 世丕丆且丅丑丁丈东
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public event Action 丘丏上丛丒丆丆丌与
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	private override event Action<丛万丕专下七丅丛丈, 一丄与三一世丁世丝> 丝丛丈丕丑丄下丏世
	{
		private add { } //Length: 186
		private remove { } //Length: 186
	}

	internal static event Action<Int32> 丟丛丗丛丄丑丑丂丙
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	public private List<丙丁丁丗丌丗丁丘丝> 一万丕丗丒三丆丙下
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal long 一业丗下丒丌丟丏下
	{
		internal get { } //Length: 171
	}

	public bool 丁不七且丞世一三与
	{
		 get { } //Length: 363
	}

	public private int 丁丕专专丁一丒一丅
	{
		 get { } //Length: 11
		private set { } //Length: 135
	}

	public override bool 丁丙专丘丙丆不丕丈
	{
		 get { } //Length: 3
	}

	public string 丂不丅与丒三丐业丒
	{
		 get { } //Length: 30
	}

	public string 七一七世丏丗丞万丌
	{
		 get { } //Length: 643
	}

	public int 七丗丅与七一不丐丆
	{
		 get { } //Length: 7
	}

	public Nullable<TimeSpan> 丄丈丙世业一丟丟丁
	{
		 get { } //Length: 325
	}

	public private 三丂东丂丏丄丂上上 丆丛下专上丈丒七丘
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public Nullable<TimeSpan> 万丟丒业丛不丝与丞
	{
		 get { } //Length: 325
	}

	public private GameEventData 丈丄丐业一下丝一且
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public 丙丁丁丗丌丗丁丘丝 三丈万七丈丁丌丞丗
	{
		 get { } //Length: 299
	}

	public List<GameCurrencyData> 三业专丌丑丘丏上丁
	{
		 get { } //Length: 30
	}

	private override 一丄与三一世丁世丝 上七上下丘丌丕丏上
	{
		private get { } //Length: 23
	}

	public string 上丅丛丘丁丑丈丈上
	{
		 get { } //Length: 46
	}

	public string 下丅专丘下丗丂三万
	{
		 get { } //Length: 2370
	}

	public string 下业丗丘且业专不丏
	{
		 get { } //Length: 3272
	}

	internal int 丌丆丟专与一丐丘与
	{
		internal get { } //Length: 155
	}

	private override bool 丌东专业丞上上与丟
	{
		private get { } //Length: 7
	}

	private List<业东业且丅丆三世丛> 不三与三丄丁丄丙丌
	{
		private get { } //Length: 116
	}

	public List<丙丁丁丗丌丗丁丘丝> 不丒世东丘万丄丈丕
	{
		 get { } //Length: 5
	}

	public string 与不三七一丈上世丁
	{
		 get { } //Length: 123
	}

	internal bool 丏不丘丘专丙丙世丙
	{
		internal get { } //Length: 154
		internal set { } //Length: 36
	}

	public override DateTime 丏东不三丅丙七丑丙
	{
		 get { } //Length: 109
	}

	public GameEventType 丏丝丙不丄与下丞专
	{
		 get { } //Length: 29
	}

	public List<GameEventRewardData> 丐业一丂丛丄丐丅丒
	{
		 get { } //Length: 30
	}

	internal Dictionary<String, Object> 丑丗世丏丌丙丄丄丙
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal bool 专丆丗丒万下上一丟
	{
		internal get { } //Length: 31
	}

	public private List<丙丁丁丗丌丗丁丘丝> 专丘丅三丌丟不下丈
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public bool 专丞丞丂东丐丝业丒
	{
		 get { } //Length: 170
	}

	public 丙丁丁丗丌丗丁丘丝 且东一丂丙与不丅业
	{
		 get { } //Length: 164
		 set { } //Length: 153
	}

	private override 丛万丕专下七丅丛丈 且丟丑丂与丑丞丅一
	{
		private get { } //Length: 8
	}

	private Nullable<DateTime> 丕与丐丁丙且丕丌专
	{
		private get { } //Length: 51
	}

	public int 丕世丕与丏三丁丛七
	{
		 get { } //Length: 236
	}

	private override int 丕丛万丗丙丅丂丏七
	{
		private get { } //Length: 282
	}

	public bool 丘业上专丆下丕业丌
	{
		 get { } //Length: 149
	}

	public string 丘丟三不丟丈丕下下
	{
		 get { } //Length: 499
	}

	public internal string 丙丌丅下丕东丕丈丕
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public string 业丈丅丘不丌丐且不
	{
		 get { } //Length: 402
	}

	public bool 业丌不专且丂丏丛世
	{
		 get { } //Length: 22
	}

	private string 业丌丟丕丈丕不不专
	{
		private get { } //Length: 78
	}

	internal long 业且丅上丗丘七丙丘
	{
		internal get { } //Length: 171
	}

	public override DateTime 丛丄丈上丑丄丒一三
	{
		 get { } //Length: 109
	}

	private override List<不丟丄三丞丑丛丏丘> 丛万丝丗丞丑东且丗
	{
		private get { } //Length: 7
	}

	private override int 丝丙世业丄世丈丒丈
	{
		private get { } //Length: 282
	}

	public string 丞丐丌一专丛丒七世
	{
		 get { } //Length: 78
	}

	internal 丝丒七不丟丄丕下丄(丛万丕专下七丅丛丈 三丄丛丛丌丂三丂丏, GameEventData 上丗丝万七丅丏万且, DateTime 万丑丌不丒丑万丏丄, DateTime 丘丒丟上丘丅三万丄) { }

	public override void Dispose() { }

	public void Remove() { }

	private override 丛万丕专下七丅丛丈 一丁上丒丙业万丒丄() { }

	private List<业东业且丅丆三世丛> 一丂丅丄丅丆丛丝丘() { }

	internal static string 一丂丏丒丒下丕丆丕(string 丙丝不一且一七下丈) { }

	public bool 一丌三丙丆丂丆丒上(丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝, bool 丕七丗丆世三丝丆丗, bool 丟业与专世丑业丄丙, List<且丄丅丑丟丂一丅丆> 丁丌且丞世上丆丐丈, out GameEventItem 万丙且丕丑丛丕下下, out GameEventItemContainer 丂丕丙丄不丟丁丙丏) { }

	[CompilerGenerated]
	internal static void 一丌下丈丁丐丗业世(Action 丞丟丙丅下万丒丙七) { }

	public string 一丐专丁丕三丞丌且() { }

	[CompilerGenerated]
	internal static void 一丐丕丌丌一业丘丏(Action<Int32> 丞丟丙丅下万丒丙七) { }

	internal static int 丁丂东丝丑一丛丌不(GameEventItemContainer 一一业丏万三丟丆不, GameEventItemContainer 丙丒丂丆丛专丟丟专) { }

	public bool 丁丄丝丌下丁上业万() { }

	internal bool 丁丛与丐丒上专与丅(Nullable<Int64> 丒上丅丌丛上不一丏 = null) { }

	[CompilerGenerated]
	public void 丂丂丞丒丆丑一世不(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丂七丞专丂丝丒丌上(List<丙丁丁丗丌丗丁丘丝> 丞丟丙丅下万丒丙七) { }

	public string 丂三丁且丁丑下丝丑() { }

	[IteratorStateMachine(typeof(丑丆丞丑上且业专上))]
	private IEnumerator 丂上丆丒丌丞丐丂上() { }

	private List<GameEventItemContainer> 七一七万丘丈上七丛(丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝, int 丌丈丒丂世丐丅丞丙) { }

	[CompilerGenerated]
	public static void 七下下丅丁丆丛丂丅(Action 丞丟丙丅下万丒丙七) { }

	private void 七业七丟丏丆与丈丟(int 东三丑丗丟丟丑丘与) { }

	public 丙丁丁丗丌丗丁丘丝 七丞东丛丆三下丁丈() { }

	private void 丄三丙丟丏丑丞丙丌(丌专丂与与上丈丐丌 不丘丑丅丗丌丐专丆) { }

	[CompilerGenerated]
	public void 丄丗丗七丂东专丙业(Action 丞丟丙丅下万丒丙七) { }

	private string 丅丆丛丑丐上丗丌七() { }

	internal bool 丅三世丑丒丏三丞丆() { }

	public string 丅专万丕万丂丗丏业(int 丆东丑世上丄丝万世 = 1) { }

	public string 丅业三与东上丏丆万() { }

	private override void 丆万丂丆丛丛业与丙(Action<丛万丕专下七丅丛丈, 一丄与三一世丁世丝> 丞丟丙丅下万丒丙七) { }

	public bool 丆丈且丛且丛丏七专() { }

	private void 丆不一丑丙东丟三丂(int 丞丟丙丅下万丒丙七) { }

	public string 丆丕一丟丙丌丌丈丝() { }

	public void 丆东丂三丝丆丄丏丒(GameEventData 上丗丝万七丅丏万且, DateTime 万丑丌不丒丑万丏丄, DateTime 丘丒丟上丘丅三万丄) { }

	[CompilerGenerated]
	public GameEventData 丆丞东丌丘丅业丅丄() { }

	internal bool 万上七世东丕丅丙且(Nullable<Int64> 丒上丅丌丛上不一丏 = null) { }

	public int 万丗丁丞且丂万与丆() { }

	public int 万业丛丌丐丁不东丘(丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝) { }

	public void 丈七丁丈丄世世丑七() { }

	private static void 丈丏丂专且业丐丒丄(GameEventItemData 万丙且丕丑丛丕下下, IReadOnlyDictionary<Int32, 上丕丂业丈丐七丆上> 丏丂世丕丌丗丆专丘, HashSet<GameEventItemData> 丌丝丌丞丟万丂且丒) { }

	public string 丈丘东七与专丂丗业() { }

	internal static int 丈业不丕丗丒丂丒丝(DroppedItemData 一一业丏万三丟丆不, DroppedItemData 丙丒丂丆丛专丟丟专) { }

	private override List<不丟丄三丞丑丛丏丘> 三上丁丐丁不丂丅三() { }

	public void 三丒七上丅七丑业丞() { }

	internal static string 三丒世丈丝世丙丏丈(string 丙丝不一且一七下丈) { }

	private Nullable<DateTime> 三丙业不东丆三丗丝() { }

	internal void 上一丟丈丟丄丗丞丐() { }

	public List<GameCurrencyData> 上丈丟七下丂且丆丏() { }

	[CompilerGenerated]
	private void 上三丏丅丕东上下不(Dictionary<String, Object> 丞丟丙丅下万丒丙七) { }

	private List<不丟丄三丞丑丛丏丘> 上下七丕下专世丕丑() { }

	internal long 上丑万与不丞丏万丛() { }

	internal static string 上专丐丄丈三丗丒丟(int 丆东丑世上丄丝万世 = 1) { }

	[CompilerGenerated]
	internal void 上丞丒一与丅丅丘上(string 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 下下且丂下丐且下下(List<丙丁丁丗丌丗丁丘丝> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 下不丒与业丌丙丕不(Action<丛万丕专下七丅丛丈, 一丄与三一世丁世丝> 丞丟丙丅下万丒丙七) { }

	public string 下世一丁丗世丟丝丄(int 世丒与专丁丙一丅丌) { }

	public int 下丝丁万一丑丞丗丂() { }

	internal static int 下丝与东丅丒丑丆丂(GameEventItemContainer 一一业丏万三丟丆不, GameEventItemContainer 丙丒丂丆丛专丟丟专) { }

	[CompilerGenerated]
	public string 下丟丝丘丛丙丆丑三() { }

	public GameEventType 丌丐丗丙丗丐下丗丄() { }

	[CompilerGenerated]
	private bool 丌丒丙丑丞丁丏丞丛(丙丁丁丗丌丗丁丘丝 不丆上东丆东丘丆丒) { }

	private static bool 丌东丈丒丏丅丁丝丆(int 丙丝不一且一七下丈) { }

	internal bool 不下丒丄丕一丆丄上(上丕丂业丈丐七丆上 丗下一东丒丟丙七东) { }

	private static void 不与丂东东丗丂丏丅(int 丙丝不一且一七下丈, bool 丁丁丗东世丈丄丑世) { }

	private void 不丘丆三丂下丏丅丈() { }

	public void 不丝丝下丅万专不业(List<GameEventItem> 与万丒东东丗丕下丑, int 丟万丙丙丘且丛三下, bool 丟丈丞世且一下上丘) { }

	public void 不丟丞且丆一丏丟丒(丙丁丁丗丌丗丁丘丝 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public 三丂东丂丏丄丂上上 与世丅丏丒丕丐丑东() { }

	private static int 与丛丝丌丙业业世丗(string 丕丑丂丛业丅东丐丙) { }

	public 丙丁丁丗丌丗丁丘丝 丏不业丁丗丂丁丝丘() { }

	public override bool 丏丕三丗世丈丁丒丂() { }

	internal static int 丏丝世丂丙与丈且丒(GameEventItem 一一业丏万三丟丆不, GameEventItem 丙丒丂丆丛专丟丟专) { }

	internal bool 丐上丁一丌丄东丕丝() { }

	private override int 丐丕丑且丕下丑丌丗() { }

	private void 丐丞丁且上三丆与业(与万丒丆丟丏丂丘万 丕世上丌丆丌丑丆且) { }

	public string 丑丈丞上丑下世丏丗() { }

	public Nullable<TimeSpan> 丑丏丆业丌且丑丌万() { }

	[CompilerGenerated]
	public List<丙丁丁丗丌丗丁丘丝> 丑丝丙与丝世不丒丁() { }

	internal static void 丑丞与丟一上丂丟一(string 丙丝不一且一七下丈) { }

	public void 丒丁丅七丑丅丛且上() { }

	internal static string 丒专上东丙与丕且丘(string 丞丌丞业下丂东丝上) { }

	private override void 专一丝丄与业丏丛不(Action<丛万丕专下七丅丛丈, 一丄与三一世丁世丝> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal Dictionary<String, Object> 丗一丂丆上丆丈丂丁() { }

	internal GameEventRewardData 丗丄业丏丗且且丛丆(与丁东一丛丕不丄丞 丞丒丄丗丘丐丝不丑) { }

	[CompilerGenerated]
	public void 丗万丐三万不与丐丏(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public List<丙丁丁丗丌丗丁丘丝> 丗万业丁专丒下丕七() { }

	[CompilerGenerated]
	public void 丗万丞且业业与丆世(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丗三上丟丒上下丘丗(Action<Int32> 丞丟丙丅下万丒丙七) { }

	public void 丗丌丗上丕丐丄丏三(Nullable<Boolean> 丙丝丈业不丆丝万世 = null) { }

	private override 丝丌丟丝丌七丑一丈 丗与丑不三不上丘丐(丝丁丐世上丟下丁丙 丕丕丂丏下丝业丈七) { }

	private static void 丗丕不丆上丕丁丂丒(GameEventItemData 万丙且丕丑丛丕下下, 上丕丂业丈丐七丆上 不专且丈业丗丛丙丈) { }

	[CompilerGenerated]
	public void 且丂丕丒丝丞业丘丄(Action 丞丟丙丅下万丒丙七) { }

	private override bool 且丂丙丘三丞丘且三() { }

	public bool 且丕丕丈一下业下丅() { }

	public List<丙丁丁丗丌丗丁丘丝> 且东丘丛丟丙三丘业() { }

	private static bool 且东东丙世丈万丏万(GameEventChestData 上丗丝万七丅丏万且) { }

	private bool 丕一丁丅丐丐丕丙下() { }

	public override DateTime 丕万世丗丙下丑丑世() { }

	[CompilerGenerated]
	private bool 丕丌上且丄丏丗丁丄(EventCurrency 丂业上丁七丆丐七且) { }

	[CompilerGenerated]
	public void 世上丂丐专世丟丟下(Action 丞丟丙丅下万丒丙七) { }

	public string 世丌丂不丟丅丘丟一() { }

	internal long 丘丐丑丏丌丐且丏丟() { }

	public bool 丘丘丆丙七丗丏一世(GameEventItem 万丙且丕丑丛丕下下, bool 丟丈丞世且一下上丘, bool 丅业业丟专专且丅丅 = true) { }

	[CompilerGenerated]
	internal static void 丘丝三且万丄丝丂丐(Action<GameEventType, 上丕丂业丈丐七丆上> 丞丟丙丅下万丒丙七) { }

	public bool 丙三丑丅丘与丐丅丙() { }

	internal void 业丂东丟丌丁丕丞丝(Nullable<Int32> 丌丐丞丈丛丄世丂丄, Dictionary<String, Object> 丘下与丑丁下世丂丛) { }

	internal void 业丌丂丂一丆丌不丂(int 丗丟世下不不丂丄丁) { }

	private override 一丄与三一世丁世丝 业丐东专丝一丕七丗() { }

	[CompilerGenerated]
	internal static void 业丒丞丆丘丑丒丟专(Action 丞丟丙丅下万丒丙七) { }

	private void 业丙丗丞丁专世丛丗(三下丒丞丗丛丒下丘 丕世上丌丆丌丑丆且) { }

	public List<GameEventRewardData> 业丝七丝丌丐丏丙丄() { }

	internal void 丛丁业丏丆丑丛与世(bool 丞丟丙丅下万丒丙七) { }

	internal bool 丛丄业丆三丁不丕且() { }

	private void 丛丆丝丑世丛丂丒丘(InappRememberedBonus 丂丑下丌丌专东下三) { }

	private void 丛丈丛丈丟丘东丕一() { }

	internal static int 丛上丏丟一丝七上丕(GameEventItemData 一一业丏万三丟丆不, GameEventItemData 丙丒丂丆丛专丟丟专) { }

	public Nullable<TimeSpan> 丛丙丐三丈丟三万丕() { }

	internal int 丛丙丟丈丗丄万万丞() { }

	internal bool 丛丛东与丘东七东业(DateTime 丕丂丑丁丐万业三丟) { }

	public string 丛东丄丙丏丄丅丁三() { }

	[CompilerGenerated]
	private void 丛东上丘一上丕丕丏(GameEventData 丞丟丙丅下万丒丙七) { }

	private Nullable<DateTime> 东一丐丟专七不丑万(Nullable<Int64> 丒上丅丌丛上不一丏 = null) { }

	internal void 东下业与丏丛与七丞(丌专丂与与上丈丐丌 不丘丑丅丗丌丐专丆) { }

	private void 丝七三丟丂丘丗丘丅() { }

	private static void 丝丅丂下丐下不丏七(GameEventItemData 万丙且丕丑丛丕下下, string 且三丌丏业丁且下丂, ref List<与丘专丆且丌不丐不>& 丒业七丌三丁丐丟丕, ref List<GameEventItemData>& 丛丂丗东丄丆丟三上, HashSet<GameEventItemData> 丐丈丒丐丌一丞七一) { }

	private override int 丝丌丘丗丕不丆东世() { }

	[CompilerGenerated]
	internal static void 丝丗丝不丝丛丆丅丄(Action<GameEventType, 上丕丂业丈丐七丆上> 丞丟丙丅下万丒丙七) { }

	public string 丝丞一丂丘七丟丄且() { }

	internal 丏丁丅丝东专丗丕丗 丞丌丈丕三一丙丟丅(bool 丟丈丞世且一下上丘, int 丟万丙丙丘且丛三下) { }

	internal static bool 丞丘丌上丐且丕丐不(string 丕丑丂丛业丅东丐丙) { }

	[CompilerGenerated]
	internal void 丞丟专丄丞丒且丁丈(Action<丛万丕专下七丅丛丈, 一丄与三一世丁世丝> 丞丟丙丅下万丒丙七) { }

	public override DateTime 丟丁且丙专丂世丆丈() { }

	public int 丟三丟丈不丆下丅东() { }

	[CompilerGenerated]
	private void 丟丗万丗且不丂丅丕(三丂东丂丏丄丂上上 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public static void 丟丟丂七丁丅不业世(Action 丞丟丙丅下万丒丙七) { }

}
