namespace Rilisoft;

public abstract class 丙丁丁丗丌丗丁丘丝
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameEventItemContainer, Int32> <>9__100_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丒丕丂且丙丁上七丌(GameEventItemContainer c) { }

	}

	internal class ChestProgressDataObject : ISerializationCallbackReceiver
	{
		[SerializeField]
		private int _freeSpinTimerStart; //Field offset: 0x10
		[SerializeField]
		public List<Int32> ContainersPositions; //Field offset: 0x18
		[SerializeField]
		public int CurrentLap; //Field offset: 0x20
		[SerializeField]
		public List<Int32> DropContainersHistory; //Field offset: 0x28
		[SerializeField]
		public List<Int32> DroppedContainers; //Field offset: 0x30
		[SerializeField]
		public List<Int32> ExcludeContainers; //Field offset: 0x38
		[SerializeField]
		public bool LastLapRewardGetted; //Field offset: 0x40
		[SerializeField]
		public int LastResetTime; //Field offset: 0x44
		[SerializeField]
		public int ResetInterval; //Field offset: 0x48
		[SerializeField]
		public int SpinsCount; //Field offset: 0x4C

		public Nullable<DateTime> FreeSpinTimerStartAt
		{
			 get { } //Length: 165
			 set { } //Length: 293
		}

		public ChestProgressDataObject() { }

		public Nullable<DateTime> get_FreeSpinTimerStartAt() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

		public void set_FreeSpinTimerStartAt(Nullable<DateTime> 丞丟丙丅下万丒丙七) { }

		internal ChestProgressDataObject 七丞丒丐丘丛丂丗丁() { }

		internal static ChestProgressDataObject 丏丑不下丂丂丌不万(Dictionary<String, Object> 与丒三东丅丐丈东丕) { }

		internal Dictionary<String, Object> 丗丛不上丂丆东丁丑() { }

		internal static Dictionary<String, Object> 丝三一丟丂丅丌丕一(GameEventType 世下丘东专丏丏业与, ChestProgressDataObject 丄世业下且丅一丏且, ChestProgressDataObject 丝丅一下丒一世丂丂) { }

		internal ChestProgressDataObject 丞丟丌东专丈丏丘上() { }

		internal Dictionary<String, Object> 丟丕东专丆万丆丈丈() { }

	}

	internal enum SpinRule : int
	{
		Default = 0,
		Dice = 1,
	}

	[CompilerGenerated]
	private sealed class 丗七且丑专丛丟一丑
	{
		public GameEventItemContainer container; //Field offset: 0x10

		public 丗七且丑专丛丟一丑() { }

		internal bool 丆丗上丟丂七丟上丏(GameEventItemContainerData d) { }

	}

	[CompilerGenerated]
	private sealed class 且丛丏丌丅三丄与丁
	{
		public int containerId; //Field offset: 0x10

		public 且丛丏丌丅三丄与丁() { }

		internal bool 业且丈下丞丑丙丒丛(GameEventItemContainer c) { }

	}

	internal const int 不与不丏丙丙丈丏丄; //Field offset: 0x0
	internal const int 东丘丌三丏三丗与下; //Field offset: 0x0
	internal const string 丛七丁丟丏丆万丗三; //Field offset: 0x0
	internal const string 丕丁世七七丁上丒丆; //Field offset: 0x0
	internal const string 丟下丅且七丗业丏丟; //Field offset: 0x0
	private static readonly string 丞丐丆丟丄丂丁七丗; //Field offset: 0x0
	internal const int 与丘丝与丞丁世丟专; //Field offset: 0x0
	internal const int 丟与万丏万丂七丟万; //Field offset: 0x0
	internal const int 且丂丛丗丗丈丝丒丂; //Field offset: 0x0
	internal const string 丙一丆丟丘丘丂丂丒; //Field offset: 0x0
	private List<GameEventItemContainer> 丈七且丈丛一丗世丆; //Field offset: 0x10
	private GameEventChestData 且丐丄丕一且丏三丛; //Field offset: 0x18
	private ChestProgressDataObject 不丛丌丄丙且七丑丂; //Field offset: 0x20
	private 丑丑丗丂丝丗丕三专 一丈丏业丄丐丒丈丄; //Field offset: 0x28
	private 丑丑丗丂丝丗丕三专 七万三丟业丟一丝万; //Field offset: 0x30
	[CompilerGenerated]
	private string <丁丁丌丞业丛丕丞丈>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <且丈一丌东丂丑丝专>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <且下丞且丄丘丛专与>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <业且丑丑丈丏万丛丞>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private GameEventItem <不丏丝丕丝一业丄且>k__BackingField; //Field offset: 0x58

	public Nullable<DateTime> 一三丏丅专丈与丏一
	{
		 get { } //Length: 180
		 set { } //Length: 312
	}

	public override string 丁七且与一丏丒丒丘
	{
		 get { } //Length: 408
	}

	public Nullable<DateTime> 丁丘三不丒丂丆丕七
	{
		 get { } //Length: 36
	}

	public int 丂不丅与丒三丐业丒
	{
		 get { } //Length: 26
	}

	public override List<GameEventItemContainer> 丂业与丁一丌专丁东
	{
		 get { } //Length: 77
	}

	public private string 七丗丅与七一不丐丆
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal 丘丒七万丁丅下且丆 丆丒不三不丘丑丘三
	{
		internal get { } //Length: 30
	}

	public int 万丅万丂丛丏丆东丑
	{
		 get { } //Length: 29
	}

	public int 万丙不丂三且丐丑丏
	{
		 get { } //Length: 29
	}

	public Nullable<TimeSpan> 万丟丒业丛不丝与丞
	{
		 get { } //Length: 510
	}

	public GameEventChestData 丈丄丐业一下丝一且
	{
		 get { } //Length: 5
	}

	public private int 上业丅下下丂三丟丕
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private GameEventItem 下且丝丛专七丏丅专
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override bool 丌丌丟丟万丘丌七七
	{
		 get { } //Length: 7
	}

	public Texture 丌丕丅丄且丙下且一
	{
		 get { } //Length: 474
	}

	internal abstract 丘丒七万丁丅下且丆 不与不丞一万三丐丌
	{
		internal get { } //Length: 0
	}

	public SpinRule 与丐丙丟上一丙丌丌
	{
		 get { } //Length: 29
	}

	internal ChestProgressDataObject 丐且专丛东丌丕丕一
	{
		internal get { } //Length: 5
	}

	public Nullable<TimeSpan> 丑丛下丂丐丟丗丄丆
	{
		 get { } //Length: 650
	}

	public abstract List<GameEventItemContainer> 丑丝不且丄万丙上七
	{
		 get { } //Length: 0
	}

	public bool 丒业东下丌丅丏七东
	{
		 get { } //Length: 33
	}

	public bool 专丗不下丑丗业丟丄
	{
		 get { } //Length: 275
	}

	protected ChestProgressDataObject 且丅丞丙丌丄丈丒丄
	{
		 get { } //Length: 5
	}

	public bool 世上世丟万与丛丏丅
	{
		 get { } //Length: 90
	}

	public Nullable<DateTime> 丘丂丐上丐与丒丑丑
	{
		 get { } //Length: 36
	}

	public bool 丙丙丆万丞丘丝丈丐
	{
		 get { } //Length: 431
		 set { } //Length: 3
	}

	public bool 丙丛下丒丝世下丙且
	{
		 get { } //Length: 426
	}

	public private string 业丕丙三一丌一七丒
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string 丛万丕专下七丅丛丈
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public int 丝业万丟丁丐丅下丁
	{
		 get { } //Length: 11
	}

	public int 丝东丘丟丁丂丝丄上
	{
		 get { } //Length: 11
	}

	private static 丙丁丁丗丌丗丁丘丝() { }

	protected 丙丁丁丗丌丗丁丘丝() { }

	public Nullable<DateTime> 一一丅丈丅丗上东一() { }

	public override List<GameEventItemContainer> 丁丆丛七丄与丕丟丗() { }

	public bool 丁且不东丝丛七不丞() { }

	public Nullable<DateTime> 丁东丘丗世丘丑丙专() { }

	public abstract List<GameEventItemContainer> 丂丅丑丄丝丙七七丅() { }

	[CompilerGenerated]
	public GameEventItem 丂三丏丗世一三专世() { }

	public bool 七丕丑丂丒丕丝丒七() { }

	public void 丄丟丅丛丛丘与丛丆(bool 丞丟丙丅下万丒丙七) { }

	public void 丆丁丙下万丛且丟一() { }

	public override void 丆东丂三丝丆丄丏丒(GameEventChestData 一丕丞丗东上东丂丒, string 丙丝不一且一七下丈, int 丐丕专万上丑一万丄) { }

	public GameEventChestData 丆丞东丌丘丅业丅丄() { }

	public bool 万业上业丑丑丘世丙() { }

	[CompilerGenerated]
	public string 万东丁丏且七丏业三() { }

	protected ChestProgressDataObject 万丟与丝世三丝丈丌() { }

	public int 丈丘东七与专丂丗业() { }

	public void 三丁业七丐业一丙丏(与丐丙丟上一丙丌丌 丂丏丆丏丝东丅丂丑, int 一丐丘丅丛丑丆丈丞) { }

	public bool 下下下一丅下七丘丒(Nullable<与丐丙丟上一丙丌丌> 丂丏丆丏丝东丅丂丑 = null) { }

	public Nullable<DateTime> 下丛丌三丁丁且丛七() { }

	internal static Texture 丌丆丐丟丐世专专丅(string 与不专且丙丌丒上丑) { }

	[CompilerGenerated]
	private void 丌丌丙丞丁丞业丆专(string 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public int 不下丈丌专丗与下丘() { }

	public void 不不丞丟丈丆丄丑东(与丐丙丟上一丙丌丌 丂丏丆丏丝东丅丂丑, int 一丐丘丅丛丑丆丈丞) { }

	public int 不且丒万丅丕丝万丗() { }

	public bool 与丆丑上丙丌丝丐丛(int 一丐丘丅丛丑丆丈丞 = 1) { }

	public bool 丏丐丌丒万丛三丌丛() { }

	internal static string 丏业三世丄专七与丝(int 丟万丙丙丘且丛三下) { }

	public bool 丐丗丂上丟与丅丑业() { }

	internal static string 丐世丕丞万三丟丅业(int 丟万丙丙丘且丛三下) { }

	public Texture 丑丁丒专且丐丐三专() { }

	[CompilerGenerated]
	private void 丑丕七丌丄丕七丞丗(GameEventItem 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丑世丘丏丅丘丁业上(int 丞丟丙丅下万丒丙七) { }

	internal abstract 丘丒七万丁丅下且丆 丒世丘丗丅三世与丞() { }

	internal ChestProgressDataObject 专丐丂丞三丅丞丞丕() { }

	public int 专丑万丟与丞丝七丌() { }

	internal 上丕丂业丈丐七丆上 专丝丗丞丅一丐丞丙() { }

	public void 丗丌丗上丕丐丄丏三(Nullable<Boolean> 丙丝丈业不丆丝万世 = null) { }

	public int 丗与丟丛丈丌丏丗丄() { }

	[CompilerGenerated]
	private void 丘丂丟丆世上丕丌与(string 丞丟丙丅下万丒丙七) { }

	public override string 丘丐七丞世丕丕丝丄() { }

	public override void 丘丑丑万丘丑丑丂上() { }

	internal static string 丙万与万丏丏丆东丙(int 三丄丛丛丌丂三丂丏) { }

	public int 丙世业丄丘丂丆七丌(Nullable<与丐丙丟上一丙丌丌> 丂丏丆丏丝东丅丂丑 = null) { }

	public override bool 业一世丆丒丌丆丅丏() { }

	[CompilerGenerated]
	private void 业一丘丆与丑不丛丝(string 丞丟丙丅下万丒丙七) { }

	internal static string 业丑丗下丐且且丞丕(int 丟万丙丙丘且丛三下) { }

	public bool 业丞丒世丁丛丄丁东() { }

	public void 丛丅丅上且丕丙丈丐(Nullable<DateTime> 丞丟丙丅下万丒丙七) { }

	internal 丘丒七万丁丅下且丆 丛丆丗丛丂丑丕上丄() { }

	public override void 丛丈丛丈丟丘东丕一() { }

	public static SpinRule 丛三丝一丏七万丕丈(string 丟丛丘专万丞丐丗丂) { }

	public Nullable<TimeSpan> 丛丙丐三丈丟三万丕() { }

	public GameEventItemContainer 丝七丆丝丄丌丛业丗(GameEventItem 万丙且丕丑丛丕下下) { }

	public GameEventItemContainer 丝七丆丝丄丌丛业丗(int 业丄业丈丙丂下丑上) { }

	public int 丝丕三丟丑丙与下丙() { }

	public Nullable<TimeSpan> 丞丌丅丌与专丏业丙() { }

	public bool 丞丒丈专且丂专专丕(Nullable<Int64> 丒上丅丌丛上不一丏 = null) { }

	public override void 丞丗与业业丁丙丑丒() { }

	public SpinRule 丞世丒丄三丈专丂丆() { }

	public override void 丟七专丐丑七丄且上() { }

	[CompilerGenerated]
	public string 丟三丟丈不丆下丅东() { }

	internal static int 丟上一世与丄世丛万(string 与不专且丙丌丒上丑) { }

	[CompilerGenerated]
	public string 丟丝丂丑与丁丅丅丘() { }

}
