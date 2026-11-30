//Type is in global namespace

internal sealed class RedLightController : VTableHolder, 三上丏丆东丙下丂丐
{
	public enum 三万丈丘上不丏七丒 : byte
	{
		None = 0,
		Waiting = 1,
		InMatch = 2,
	}

	public enum 业下三专丅专丑三下 : int
	{
		Moved = 0,
		TimedOut = 1,
		Damaged = 2,
	}

	public static RedLightController Instance; //Field offset: 0x0
	public Transform startPoint; //Field offset: 0x30
	public Transform finishPoint; //Field offset: 0x38
	public RedLightDoll doll; //Field offset: 0x40
	public RedLightSoundSystem soundSystem; //Field offset: 0x48
	public double matchTime; //Field offset: 0x50
	public double maxRunningTime; //Field offset: 0x58
	public double minRunningTime; //Field offset: 0x60
	public double maxStoppingTime; //Field offset: 0x68
	public double minStoppingTime; //Field offset: 0x70
	public double stoppingDamageDelay; //Field offset: 0x78
	public double damageAmount; //Field offset: 0x80
	public double damageFrequency; //Field offset: 0x88
	public int minTrapsPercent; //Field offset: 0x90
	public int maxTrapsPercent; //Field offset: 0x94
	public float jumpCoef; //Field offset: 0x98
	public float speedCoef; //Field offset: 0x9C
	public double stopSafeTime; //Field offset: 0xA0
	public double inertionCoef; //Field offset: 0xA8
	private bool 与丄丁三丐丛丄业丅; //Field offset: 0xB0
	private int 丄丌丒三丗一世丒丄; //Field offset: 0xB4
	private float 三丐丛丅东丅丐丝且; //Field offset: 0xB8
	internal double 丏丟丈且丄丙万丁丝; //Field offset: 0xC0
	private String[] 丁专丕丌丈丁丞丏专; //Field offset: 0xC8
	private String[] 丌丌下丛丐万万丙丗; //Field offset: 0xD0
	private bool 且丟丅专丆丐东丑丒; //Field offset: 0xD8
	private float 一丈一丘丒业丏七丞; //Field offset: 0xDC
	private float 三丝丕丛丟且东丑与; //Field offset: 0xE0
	private double 且丆万一且东丘丒一; //Field offset: 0xE8
	private List<Double> 丐丒一世丌丝业且丞; //Field offset: 0xF0
	public List<TrapsSector> trapsSectors; //Field offset: 0xF8
	private float 丅丏丄丑上丙丛丂丟; //Field offset: 0x100
	private float 东东丌专下丐与丁丁; //Field offset: 0x104
	private bool 三丌丏七东丈丐且丑; //Field offset: 0x108
	private bool 丝专东与丕丁丕丟东; //Field offset: 0x109
	private int 丟丌且丂丈丞丒丟业; //Field offset: 0x10C
	private float 丒东丐下丄世上丟丘; //Field offset: 0x110
	internal float 丕一三七丆丝且丘丒; //Field offset: 0x114
	private int 丞与一丕七不丑丛丅; //Field offset: 0x118
	private 业下三专丅专丑三下 专与丁一丅下东丌七; //Field offset: 0x11C
	private bool 丒丙上丐丐丌东万与; //Field offset: 0x120
	private float 丐丂专丞丅丘东丑丑; //Field offset: 0x124
	private 三万丈丘上不丏七丒 丁专业丟专丌丗丑专; //Field offset: 0x128
	internal Dictionary<String, 丟一丌业丒三东七业> 下专丒丅与且丈丅丈; //Field offset: 0x130

	public bool 丁万不东丝业与世且
	{
		 get { } //Length: 63
	}

	private double 丁丑丘丑下丕万上与
	{
		private get { } //Length: 437
	}

	internal float 丆丆丅业丘且丑丈万
	{
		internal get { } //Length: 105
	}

	internal 三万丈丘上不丏七丒 三七丐三丈且丆丟三
	{
		internal get { } //Length: 8
	}

	private double 上专丏一丂丏上丕丕
	{
		private get { } //Length: 147
	}

	public bool 不丂丗丁丗丈丂三丝
	{
		 get { } //Length: 26
	}

	internal static int 不世世丙丅丄丄丄丅
	{
		internal get { } //Length: 386
	}

	internal bool 与三丂丌丌丘七七丏
	{
		internal get { } //Length: 8
	}

	internal string 丏丐不七丙下丈不三
	{
		internal get { } //Length: 361
	}

	public double 丐丂上业且东七丁丕
	{
		 get { } //Length: 110
	}

	internal static bool 丐不丄丅七万东三丆
	{
		internal get { } //Length: 267
	}

	internal bool 丑丟丈丗丈不一东与
	{
		internal get { } //Length: 8
	}

	internal bool 丗丌丈不世丞丕三万
	{
		internal get { } //Length: 120
	}

	internal 业下三专丅专丑三下 丗世丁丕三世且不上
	{
		internal get { } //Length: 7
	}

	internal bool 世且万不世丗七丞丛
	{
		internal get { } //Length: 24
	}

	private double 丘万丆丘世专丘丄三
	{
		private get { } //Length: 214
	}

	internal bool 丘丘专丕专业三三与
	{
		internal get { } //Length: 136
	}

	internal bool 丛丌七丕世丘丐丄丈
	{
		internal get { } //Length: 11
	}

	private int 丛丞丂丙丐上丄不丟
	{
		private get { } //Length: 206
	}

	public RedLightController() { }

	private void Awake() { }

	public void FillAllValues() { }

	public bool get_disableAnyMoving() { }

	public double get_goTimer() { }

	public bool get_isCurrentDelayStopper() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	private void Update() { }

	public void UpdatePlayerScores() { }

	internal float 一三七上三与万丒丛() { }

	internal bool 丁丘一丈专丅丛丅且() { }

	internal void 丂丘丁丗丛丕丒丝一() { }

	internal void 七丛丞东丕丗专丏丗() { }

	internal 三万丈丘上不丏七丒 丄丙下一一七丞丄丏() { }

	private double 丅且世东世下丛丟丏() { }

	internal void 丆丏不不丐万七丌与(NetworkStartTable 上不丝三丟丟上丟业) { }

	private void 丆东丟丈业且丈丈且() { }

	private bool 万丌东与丁三七丂丅(int 丄专丄世与与丆丏丙) { }

	internal bool 万与丏丑丞丕一三丅() { }

	internal bool 丈丄丐丏世丑世丘三() { }

	internal string 丈下丌丗专业万且世() { }

	private void 丈东丈且丅七丆丘丆() { }

	private void 三与丝丅丄丂万丟丐() { }

	internal bool 三丗丆上丆丙三丂丗() { }

	private double 三丗且丑丂业丘万与() { }

	private void 三丞上七三一丄丂专(业下三专丅专丑三下 专与丁一丅下东丌七) { }

	private void 上丕丏丈丒丕东丞东() { }

	private void 下万丒七丐下丘且丄() { }

	private void 下世丘七丌且下且万() { }

	private void 丌一丘丗丑丗丅三丅() { }

	private void 丌丁下东丕丏上上一() { }

	private void 丌丗丏丑丂与丝丄业() { }

	internal static int 不丏丂东丙丂丙丆丐() { }

	internal void 丐下专丕与一丑丑与() { }

	private bool 丐丞丌丐三丄丅丄丘(int 丄专丄世与与丆丏丙) { }

	internal void 丑不丑万丗丄丂丆丝() { }

	private void 丑与丆专丈丗下丛上(三万丈丘上不丏七丒 专丂丘与下丕专一东) { }

	private void 丑丑不业万丕七业东(Hashtable 世上丅且且一世丄上) { }

	internal bool 丒丄丑万丗下丁与丐() { }

	internal bool 专丈丂三丆丝丄东丂() { }

	internal void 且丈丁丒丕丆丌丏丄() { }

	internal void 且丘专万丘丒丒七丞() { }

	internal static bool 丕世东丐丞丛专丈丑() { }

	private void 世丂且下丅一下丙东() { }

	internal 业下三专丅专丑三下 世万丕丛七丛一丆丌() { }

	private void 丘上万三丟丘丞丘丏() { }

	private int 丙丂丘三三丛世一丐() { }

	internal 三万丈丘上不丏七丒 丙东丄丅丏三丗三下() { }

	private void 业丐丅丙丙丗一丝丕() { }

	private void 丛丘丄世且丅业丈丟(int 丞业丆丘丂丞丄丕丐) { }

	private void 丛业不丈且专丘丝丆() { }

	private double 东丐丈且专丄丈万丙() { }

	private void 丝丟不丄丁不世丂专(float 丑丏丗丙丄丏丁不且) { }

	private void 丞丛丑丘丌丛东丐丌() { }

	private void 丟七业丁丐业丒丘丟(int 不业下与上丑丐与丂) { }

	private void 丟万丝与与丑丝丏丏(bool 丕丌丒与且丆丘上丟) { }

	private void 丟丐丕丒丟上丛丒丒() { }

}
