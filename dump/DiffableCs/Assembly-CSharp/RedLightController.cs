//Type is in global namespace

internal sealed class RedLightController : VTableHolder, 丌三业丗丞与丕下丅
{
	public enum 丙七丏丏丁业且丅丏 : byte
	{
		None = 0,
		Waiting = 1,
		InMatch = 2,
	}

	public enum 东三丈且丄专丐丛且 : int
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
	private bool 丒一上与丏丏且丆丂; //Field offset: 0xB0
	private int 不丐丟七三丐丛丒与; //Field offset: 0xB4
	private float 且丛三且下丈万丒丏; //Field offset: 0xB8
	internal double 丅丟东丘丞丟上丄丈; //Field offset: 0xC0
	private String[] 一万与丕丌下上世世; //Field offset: 0xC8
	private String[] 丞丛专与丛丄丂丛丗; //Field offset: 0xD0
	private bool 丂上丈丛一丌专丁世; //Field offset: 0xD8
	private float 丝丞且丄世丐丞丘世; //Field offset: 0xDC
	private float 世丘七七丛专丕东丐; //Field offset: 0xE0
	private double 丞万下上丒七丅丒丒; //Field offset: 0xE8
	private List<Double> 与丆丅丌丑与丝丐丁; //Field offset: 0xF0
	public List<TrapsSector> trapsSectors; //Field offset: 0xF8
	private float 丞丏三万不丟丏下业; //Field offset: 0x100
	private float 万万丗三丄上丑丒丗; //Field offset: 0x104
	private bool 丕且丘与上东丏业丕; //Field offset: 0x108
	private bool 丅丆下且不丝丌丙丑; //Field offset: 0x109
	private int 业丐七丄不丞专丏上; //Field offset: 0x10C
	private float 丄丅下丌丌丛丆东丏; //Field offset: 0x110
	internal float 丙丌丒丕丂丒七丌丄; //Field offset: 0x114
	private int 丝丛世丕丞世丝三丙; //Field offset: 0x118
	private 东三丈且丄专丐丛且 万与丒一丟丗一丟丁; //Field offset: 0x11C
	private bool 丌丕业丞丂丗丁丁丙; //Field offset: 0x120
	private float 丞下丕世丏三丕丘丅; //Field offset: 0x124
	private 丙七丏丏丁业且丅丏 丈下七丝下东丒不下; //Field offset: 0x128
	internal Dictionary<String, 丆不一专万丒下上丅> 丝且丂丒丛不丕业下; //Field offset: 0x130

	private double 一万业丘丝丝专万东
	{
		private get { } //Length: 147
	}

	private double 一丙丘丄丐丈上丒丏
	{
		private get { } //Length: 437
	}

	public double 丁丑一丁丅丝与丞丝
	{
		 get { } //Length: 110
	}

	internal string 丂东丏下丑丁丆专丞
	{
		internal get { } //Length: 361
	}

	public bool 丅丐丌丈丁上七丗七
	{
		 get { } //Length: 63
	}

	internal 东三丈且丄专丐丛且 丅东丑丐丆专世三丝
	{
		internal get { } //Length: 7
	}

	internal static int 丆丝不不丁上丄一丈
	{
		internal get { } //Length: 386
	}

	internal float 万丟丒业丛不丝与丞
	{
		internal get { } //Length: 105
	}

	internal bool 三丄丐丒东专丗丑丏
	{
		internal get { } //Length: 8
	}

	internal bool 三东与丂万丘七丑东
	{
		internal get { } //Length: 24
	}

	internal bool 上丂丏丘丞丌七丘七
	{
		internal get { } //Length: 11
	}

	public bool 不七丒丞七丛业丙不
	{
		 get { } //Length: 26
	}

	internal 丙七丏丏丁业且丅丏 与丈丛丗丄丆丝丏丘
	{
		internal get { } //Length: 8
	}

	private double 丐丄丞三丁丂丁丑丁
	{
		private get { } //Length: 214
	}

	internal static bool 丐丛丈万丙丅七丏丝
	{
		internal get { } //Length: 267
	}

	internal bool 丗下丙丌专七丁丝丌
	{
		internal get { } //Length: 120
	}

	internal bool 丕专业丘丙丌下一丂
	{
		internal get { } //Length: 8
	}

	private int 业丛丙与丆业丌丕上
	{
		private get { } //Length: 206
	}

	internal bool 东一丟一上丐下丂不
	{
		internal get { } //Length: 136
	}

	public RedLightController() { }

	private void Awake() { }

	public void FillAllValues() { }

	public bool get_disableAnyMoving() { }

	public double get_goTimer() { }

	public bool get_isCurrentDelayStopper() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void Update() { }

	public void UpdatePlayerScores() { }

	private void 一丆东业丘丘下专丝() { }

	private void 七丈万与丌丁丁丝丁(int 丕七丞东上与丅丟专) { }

	private void 七上下丛且丆下与上(东三丈且丄专丐丛且 万与丒一丟丗一丟丁) { }

	private void 丄丆丁不七丒丗丐上() { }

	private void 丄上丌丗丆七丘丅丄() { }

	private bool 丄丒丕丅丐丁且万丝(int 丘丗丙上且三丒丏丛) { }

	private void 丄世丌丈丒与丒丌丑() { }

	private void 丅丆东上与上万丟丑() { }

	private void 丅三丝不丌丞上丅丄() { }

	private void 丆且丑东丁丅与丒专() { }

	internal bool 万丏业一丒不丁丕下() { }

	private double 万丙丌丆东丝三万丝() { }

	private void 万丟三丟丂东丗丈丐(float 丅不七丛丁丒丗丄丅) { }

	internal string 万丟东丏丐丁东丆丛() { }

	private void 三专东东万丅专专三() { }

	internal 东三丈且丄专丐丛且 上丂下世上丅丟业丌() { }

	internal void 上丆丝丘丆三丟丟丌() { }

	internal bool 上上一丄专业丄世上() { }

	internal void 上与万丂丑丝丟丄丐(NetworkStartTable 丅丙丅丑上丂东丑丝) { }

	internal static int 上丙丙丄丌业丞丛丗() { }

	private void 下丄丏丗丐丑丞丈丝(bool 丛东丅丑丅且丒丕与) { }

	private void 下下丞三丐丑上万七() { }

	internal bool 下丒丘不下且丆丑与() { }

	internal 丙七丏丏丁业且丅丏 不丒丘世世上丙丘丘() { }

	private double 不且不三丂丘上丈丟() { }

	internal void 不丟丏丒丁丈丈上丒() { }

	private void 与丁丏万一专丞丈丆(丙七丏丏丁业且丅丏 上丈丂丒丒丆丑丝东) { }

	internal 丙七丏丏丁业且丅丏 与上不丒丘世丕三丈() { }

	private void 与丞丑丌世业丛不丛() { }

	private void 与丞东世上丅丕不丈(int 丆一万东不世上丁丗) { }

	private bool 丐丂丛三万丐丂三丄(int 丘丗丙上且三丒丏丛) { }

	private void 丑丆且七不丌与与丞() { }

	private void 丒七下丁丛万丐丑丅(Hashtable 专丌世世一丝丙丁丂) { }

	private void 丒专丑专世丒丌丏上() { }

	private double 丗丁专丕丂世丏专一() { }

	internal void 丗专丞且丒与下丆丐() { }

	private void 丗丗丛上七七世且东() { }

	private void 且丂丄一丆丁世世世() { }

	private void 且下三丛丗丛且丏万() { }

	private int 丕丟丙丕不丈丁一丌() { }

	internal void 世丟丗丐丙丂丗丆丏() { }

	internal void 丘上丝丂丄下世丄丙() { }

	internal bool 丘不丒丗丈丏丒丕三() { }

	internal bool 丘丛丝丘丗丁专一丛() { }

	internal bool 丙丘万东丌丂与丕七() { }

	internal float 丛丙丐三丈丟三万丕() { }

	internal static bool 东丂丕丅丙七业专丕() { }

	internal void 东东世三丁丐丐世专() { }

}
