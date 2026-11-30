namespace Rilisoft;

public abstract class 上上世丏丟丁丝一三
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameEventItemContainer, Int32> <>9__100_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 且一丒丆上丛不丈丅(GameEventItemContainer c) { }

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

		public void set_FreeSpinTimerStartAt(Nullable<DateTime> 丞丟丟上七丗不下丐) { }

		internal Dictionary<String, Object> 丄丝丟与一业丝丏不() { }

		internal static ChestProgressDataObject 丆三丅丙七丂丕丌万(Dictionary<String, Object> 上七丝丑丛丟不东丌) { }

		internal Dictionary<String, Object> 丌丅不下丞丂丌丈丒() { }

		internal static Dictionary<String, Object> 丌丏丕丝丗丗万丛丞(GameEventType 上丂下丄丁且丄丈东, ChestProgressDataObject 丗万丛丈世一丘丘与, ChestProgressDataObject 丘下丆丐丄丂丄上丄) { }

		internal ChestProgressDataObject 专丞且上且与业丅丘() { }

		internal ChestProgressDataObject 丝丑丝丑七丘丈丂丘() { }

	}

	internal enum SpinRule : int
	{
		Default = 0,
		Dice = 1,
	}

	[CompilerGenerated]
	private sealed class 丅专丘丑丘丏东丕业
	{
		public int containerId; //Field offset: 0x10

		public 丅专丘丑丘丏东丕业() { }

		internal bool 丅不丂丄东丏丕丐丄(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 下三丅下专丌专丙丟
	{
		public GameEventItemContainer container; //Field offset: 0x10

		public 下三丅下专丌专丙丟() { }

		internal bool 丗丈丒丙与丐丝丗不(GameEventItemContainerData d) { }

	}

	internal const int 且丞丞丝丈丅丑世不; //Field offset: 0x0
	internal const int 丑丆丂七丐丞万一万; //Field offset: 0x0
	internal const string 万世丆丝七丄万丄丆; //Field offset: 0x0
	internal const string 与与下丄丌丅丝上丂; //Field offset: 0x0
	internal const string 丐丟不丁丘东不万丂; //Field offset: 0x0
	private static readonly string 丝丏上丛丗丅丂丟专; //Field offset: 0x0
	internal const int 丆丛丏丏丟丆丙丟丁; //Field offset: 0x0
	internal const int 丅下丑丙丑东丆一一; //Field offset: 0x0
	internal const int 丟丛世下东专丞丕上; //Field offset: 0x0
	internal const string 七丘丐丁丘丛万丕上; //Field offset: 0x0
	private List<GameEventItemContainer> 专业一丝下丅丏丏丝; //Field offset: 0x10
	private GameEventChestData 七丞东丝与不且一东; //Field offset: 0x18
	private ChestProgressDataObject 丙丟丒三丈丁一丘丆; //Field offset: 0x20
	private 丁丕三丟业丟七专不 一三下上一丕东丁丞; //Field offset: 0x28
	private 丁丕三丟业丟七专不 丙下丅丄三专丂丗丙; //Field offset: 0x30
	[CompilerGenerated]
	private string <三专丁丝丘业与世不>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <丑丕世丟丘丟丁世丙>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <不丕世东丂丝丆丗丒>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <不业丕丅一世业丘丌>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private GameEventItem <业丏专丐丗三丌且丒>k__BackingField; //Field offset: 0x58

	public bool 丁丆丑丝丒丘一丗丕
	{
		 get { } //Length: 426
	}

	public bool 丁三下丞丄下丏丝丄
	{
		 get { } //Length: 90
	}

	public abstract List<GameEventItemContainer> 七丏业丗丙丂丏三丈
	{
		 get { } //Length: 0
	}

	internal abstract 七丈丂专丐丒丄专东 丄一丆万丛丛丛且丆
	{
		internal get { } //Length: 0
	}

	public bool 丄业丏且丂东丏且丐
	{
		 get { } //Length: 275
	}

	public int 丅东丟万丛丕一丄与
	{
		 get { } //Length: 26
	}

	internal ChestProgressDataObject 丆丂丗世丄下丁丏七
	{
		internal get { } //Length: 5
	}

	public Nullable<TimeSpan> 丆丆丅业丘且丑丈万
	{
		 get { } //Length: 510
	}

	public int 丆上丑且丁丁丄与丅
	{
		 get { } //Length: 11
	}

	public Nullable<TimeSpan> 丈业一与一丑丛且丄
	{
		 get { } //Length: 650
	}

	public int 丈丞丙三丏世丕丁丂
	{
		 get { } //Length: 29
	}

	internal 七丈丂专丐丒丄专东 上丗世业丐丙三七专
	{
		internal get { } //Length: 30
	}

	public private GameEventItem 下与且丝丞丟与与丕
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string 丏丈专丈丈一丑丞且
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Nullable<DateTime> 丐丌东丕万专专一丛
	{
		 get { } //Length: 36
	}

	public SpinRule 丑丐三一三专丙专丝
	{
		 get { } //Length: 29
	}

	public int 丒三丑丞丒丛丒丕且
	{
		 get { } //Length: 29
	}

	public GameEventChestData 丒丑三一丗专丒丗与
	{
		 get { } //Length: 5
	}

	public int 丒业业丞丂丐丈且下
	{
		 get { } //Length: 11
	}

	public private int 丗且丏丝丒世丌三丗
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Nullable<DateTime> 丗丟东丅丘且丙丗丕
	{
		 get { } //Length: 36
	}

	public private string 丕丂专丑与世丌万专
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string 丕丂丛与丄丅丞丟丟
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Nullable<DateTime> 丕业丝丒与丆丂三丐
	{
		 get { } //Length: 180
		 set { } //Length: 312
	}

	public override string 世丘丙万丞丟七丁丑
	{
		 get { } //Length: 408
	}

	protected ChestProgressDataObject 世丙丂业丁丈丘丘丅
	{
		 get { } //Length: 5
	}

	public Texture 世丟东丗三丐丄三丛
	{
		 get { } //Length: 474
	}

	public bool 丘丛丙丗丐丄丗丐丒
	{
		 get { } //Length: 33
	}

	public bool 丙三业丟丝丙万丆丕
	{
		 get { } //Length: 431
		 set { } //Length: 3
	}

	public override List<GameEventItemContainer> 东且丙专东丟下与世
	{
		 get { } //Length: 77
	}

	public override bool 丟一专一丁世丑丌万
	{
		 get { } //Length: 7
	}

	private static 上上世丏丟丁丝一三() { }

	protected 上上世丏丟丁丝一三() { }

	public Nullable<TimeSpan> 一三七上三与万丒丛() { }

	public SpinRule 一三丑丆丟下丞丛丐() { }

	public bool 一且丝丛下丂业七丌(Nullable<丑丐三一三专丙专丝> 丈东丟丄丐专丟丟专 = null) { }

	public static SpinRule 丁丕丑丅丒不丟丐丙(string 东万丗丑业且丅七丐) { }

	[CompilerGenerated]
	public int 丁丞上丝丆丟丌东三() { }

	internal static int 丂丑丘丈下下东万下(string 丈三丘世丁丑一丌一) { }

	internal static string 丂丘上不丙世世一上(int 一丐丈万丆丌丁下且) { }

	public bool 七丆丝丗下丈三万丏() { }

	public int 七与丕东丐三丞丝业() { }

	public int 丄一东上万三丙专丁() { }

	internal static string 丄丄丌业丁丌丏与世(int 丟丝万丏丟丑丈丗业) { }

	public GameEventItemContainer 丄且丙丕不丘世东世(GameEventItem 世丅丐丆丘业丂丒丂) { }

	public GameEventItemContainer 丄且丙丕不丘世东世(int 丂丌七且丑丛丒丘一) { }

	internal static Texture 丄丕丑丏东丞丘东丞(string 丈三丘世丁丑一丌一) { }

	public bool 丄丕且世丅丌丕三丝() { }

	public Nullable<TimeSpan> 丅一丂丘丏丗且丞三() { }

	[CompilerGenerated]
	public string 丅丈丈丞下丘下丟丒() { }

	[CompilerGenerated]
	private void 丆丗万丘丙东不丌世(int 丞丟丟上七丗不下丐) { }

	public GameEventChestData 万丁丅下三东丈东丗() { }

	public override bool 万丐下世丗丘世丑丆() { }

	public Nullable<DateTime> 万丗一丏丒世丁丘七() { }

	[CompilerGenerated]
	private void 万丟丞且世丂丏丕七(string 丞丟丟上七丗不下丐) { }

	public override List<GameEventItemContainer> 丈七丕丄一丞丐丞专() { }

	internal 七丈丂专丐丒丄专东 三丅丐丙丘东丑丝丟() { }

	public int 三专丟丝丝上丞丂丏() { }

	public bool 三东丗一丟丈丐丟丅(int 东不丅丞丞一与丗一 = 1) { }

	public Texture 上丁丝三丗且三下上() { }

	internal static string 下丆丝丐丏丏世丆丒(int 一丐丈万丆丌丁下且) { }

	public bool 不东丑丅万一且一丅() { }

	[CompilerGenerated]
	private void 与丆下万东不丈下丞(string 丞丟丟上七丗不下丐) { }

	public override void 丏丝不丐一七业丂丞() { }

	public bool 丐丐丙丅丏丈丗丄不() { }

	[CompilerGenerated]
	private void 丐专丟七丘一万丂三(string 丞丟丟上七丗不下丐) { }

	internal static string 丑丞丞丈丝丗三丅业(int 一丐丈万丆丌丁下且) { }

	public int 丒一七且三且业上丏() { }

	public bool 丒丅丕丅丞丐丗丏丁(Nullable<Int64> 世丆与世丌丆专丈东 = null) { }

	public void 丒丏丘不丆丞丂丏与(Nullable<DateTime> 丞丟丟上七丗不下丐) { }

	public Nullable<DateTime> 丒且与丌业丅丂与东() { }

	public override void 专三丈丙丅上丂业丝() { }

	public void 专丝丁丌丄丐一丙不(bool 丞丟丟上七丗不下丐) { }

	internal ChestProgressDataObject 丗七一丛专丑丌丄上() { }

	public override void 丕丁丄七东丛东三丒() { }

	public override void 丕七世东丌上不专不(GameEventChestData 丄万万丞且且丂丙业, string 上三丗业丟上丆三丌, int 与一丄丌丁丄专丘丈) { }

	public void 丕丌三世丘世丗丘丁(Nullable<Boolean> 丑丛与与丌丏与世东 = null) { }

	public Nullable<DateTime> 丕丌丟业业丐专与丆() { }

	[CompilerGenerated]
	public string 丕丑且丂丟专与丑业() { }

	public override string 丕专万专下丑丌丁丂() { }

	[CompilerGenerated]
	public GameEventItem 丕业丛丒丙丅与丟丆() { }

	public abstract List<GameEventItemContainer> 世丈上与丗七丕不丞() { }

	public int 世且上专东三三丆三() { }

	public bool 丘丁丆三丆丒丙丕下() { }

	public void 丘丒丁一且丛丝与万(丑丐三一三专丙专丝 丈东丟丄丐专丟丟专, int 东不丅丞丞一与丗一) { }

	public void 丘丕万丗一丐世万丏(丑丐三一三专丙专丝 丈东丟丄丐专丟丟专, int 东不丅丞丞一与丗一) { }

	[CompilerGenerated]
	private void 丙丝下丄上丟且专丈(GameEventItem 丞丟丟上七丗不下丐) { }

	protected ChestProgressDataObject 丙丟世专专丌不丁业() { }

	internal 丂七丙丟丛东丄丑丑 业下丐丞丒丈丌丛与() { }

	public void 业丕丗世与世专与丞() { }

	public bool 丛三丙万丏丅上丘七() { }

	internal abstract 七丈丂专丐丒丄专东 丛且丛三丝一丆丁丄() { }

	public override void 丝丂丌丄丝业丑三丁() { }

	[CompilerGenerated]
	public string 丝丞丘丂东上丑丑丁() { }

	public int 丟一三且丆三丗上丏(Nullable<丑丐三一三专丙专丝> 丈东丟丄丐专丟丟专 = null) { }

}
