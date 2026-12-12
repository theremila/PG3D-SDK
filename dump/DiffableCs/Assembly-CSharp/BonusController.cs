//Type is in global namespace

internal class BonusController : VTableHolder, 丌三业丗丞与丕下丅
{
	[CompilerGenerated]
	private sealed class 丄丌丁丝丟不不业丆
	{
		public int _ownerId; //Field offset: 0x10
		public int _previewId; //Field offset: 0x14

		public 丄丌丁丝丟不不业丆() { }

		internal bool 丏丈世世东丁丌丈丌(WeaponBonusItem _item) { }

	}

	[CompilerGenerated]
	private sealed class 丆且丘丑丐丏丘下上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BonusController <>4__this; //Field offset: 0x20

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
		public 丆且丘丑丐丏丘下上(int <>1__state) { }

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
	private sealed class 丌丂丐上下丝业万与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int step; //Field offset: 0x20
		public BonusController <>4__this; //Field offset: 0x28
		public 与万丗与丑丐丑七丙 parameters; //Field offset: 0x30
		public Vector3 force; //Field offset: 0x48
		public ItemRecord rec; //Field offset: 0x58
		public Vector3 pos; //Field offset: 0x60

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
		public 丌丂丐上下丝业万与(int <>1__state) { }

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

	internal struct 与万丗与丑丐丑七丙
	{
		internal 丕丅万万丕上世三一 丈丙丕丕上丅丗丁一; //Field offset: 0x0
		public string 丈专丘丄丈丛东丛丞; //Field offset: 0x8
		public int 丕丄丏上丝丛丈且丑; //Field offset: 0x10
		public int 丙丑世丝丗且丐三丄; //Field offset: 0x14

		public int 且万且丂丆丁三业丘() { }

	}

	[CompilerGenerated]
	private sealed class 丗丁丒丆丆下丑丌丅
	{
		public int _index; //Field offset: 0x10

		public 丗丁丒丆丆下丑丌丅() { }

		internal bool 丒丆专且且丐万丟丒(WeaponBonusPreview p) { }

	}

	[CompilerGenerated]
	private sealed class 丗丂丟丒丐世丁且一
	{
		public int owner; //Field offset: 0x10
		public int _index; //Field offset: 0x14

		public 丗丂丟丒丐世丁且一() { }

		internal bool 丏万七与丝丄丄丛丑(WeaponBonusItem _item) { }

	}

	internal static BonusController 丘下一丐丕丑与东丝; //Field offset: 0x0
	internal static List<BonusCreationZone> 丛下丆丞丛丆一业丕; //Field offset: 0x8
	public GameObject bonusPrefab; //Field offset: 0x30
	public BonusItem[] bonusStack; //Field offset: 0x38
	internal List<SettingBonus> 下万丐专专七丝上与; //Field offset: 0x40
	public GameObject bonusWeaponPrefab; //Field offset: 0x48
	public List<WeaponBonusItem> bonusWeaponStack; //Field offset: 0x50
	private float 三万丅丄上丗不业丗; //Field offset: 0x58
	public float timerToAddBonus; //Field offset: 0x5C
	private bool 丑丐东且不丁上丛丛; //Field offset: 0x60
	private bool 丛专丆丏上丒丙丆丌; //Field offset: 0x61
	private bool 东专丄且丗丁不丛下; //Field offset: 0x62
	public bool isBeginCreateBonuses; //Field offset: 0x63
	private WeaponManager 丗丟丙东万丗丏不丞; //Field offset: 0x68
	private ZombieCreator 万下一万七万丑与丄; //Field offset: 0x70
	private PhotonView 世丄与丛丌丑且世业; //Field offset: 0x78
	public int maxCountBonus; //Field offset: 0x80
	public int startCountBonus; //Field offset: 0x84
	private int 丘丂丐丑丂与三丙不; //Field offset: 0x88
	private int 业丅七丕业丞与一丒; //Field offset: 0x8C
	private Dictionary<Int32, Int32> 与一与丁丈且丄丄与; //Field offset: 0x90
	private Dictionary<Int32, Dictionary`2<String, Int32>> 丑丈丘丁丌上丏丒丘; //Field offset: 0x98
	private int 丙丈丏不丟东万七丂; //Field offset: 0xA0
	private bool 业与丆上丌丂丕上丁; //Field offset: 0xA4
	private readonly List<CampaignWeaponPickup> 丗丅七丝下丟丆下丛; //Field offset: 0xA8
	private List<WeaponBonusPreview> 丆丈丅世丝专丁下丈; //Field offset: 0xB0
	private int 万专一上丘丝三丄丁; //Field offset: 0xB8
	private int 与世七丟不三丝东丛; //Field offset: 0xBC

	private static BonusController() { }

	internal BonusController() { }

	private void Awake() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void OnPhotonPlayerConnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	[IteratorStateMachine(typeof(丆且丘丑丐丏丘下上))]
	private IEnumerator Start() { }

	private void Update() { }

	internal void 丂世丑丏且一七丏下(CampaignWeaponPickup 万丙且丕丑丛丕下下) { }

	private void 七不丌一丗世丐丂丄(int 丑世丒丗七丞丛一东, Vector3 与东专丞丁三专业丘, float 丘丕丏丂丂丝业三丕 = 0) { }

	private void 七不丌一丗世丐丂丄(Vector3 与东专丞丁三专业丘) { }

	private int 丄丞丙丆丏下世丝丏() { }

	private bool 丅世丝丏丛一丄业一(Vector3 丌丅与丙丈三丟不三, int 丑世丒丗七丞丛一东, float 丘丕丏丂丂丝业三丕 = 0) { }

	private static bool 丆丏三与东专丐丕世(int 丐丄丈业丆七丆不丕) { }

	private void 丈丏且上万不丂丐丂(与万丗与丑丐丑七丙 万丈且不世业不丌丕, Vector3 丛丝丄丄丅万一不与, ItemRecord 丄七一业世万万三丌, Vector3 丌丅与丙丈三丟不三) { }

	internal void 三专丟丙丁丌丌丘丈(int 东三丑丗丟丟丑丘与) { }

	internal void 三丞丕丗且丒丟丒丟(Vector3 丄丄丁丌东丝世丙一, string 世丅上东东下丒万丟) { }

	internal void 上丈丛三丅丘丛丙丑(CampaignWeaponPickup 万丙且丕丑丛丕下下) { }

	private void 下三丛丙丞下东丑专(int 东三丑丗丟丟丑丘与) { }

	private void 下不万丗上丙丞万一(丐下丏丘三丙上三三 丑丝东不且丂七且丞, int 东三丑丗丟丟丑丘与) { }

	private void 不丆且与且丁丒丟丞(Vector3 上东丙丐丝丏丝上丅, int 丗丟世下不不丂丄丁) { }

	internal void 不丌丝丟丗丆丄且丌(string 且丅且万且丏丟下上, int 下一丁丁专万丆世专 = -1, int 且丘丕丗丒东丑专一 = -1, float 丂丙丞东丕三与丘丛 = -1000, 丕丅万万丕上世三一 业丙丗丁丞一一丈丛 = 1) { }

	private void 与世丏三且丒丂丐丑(string 且丅且万且丏丟下上, Vector3 与东专丞丁三专业丘) { }

	internal void 丐丂且上且丆丑丟丒(Vector3 与东专丞丁三专业丘) { }

	internal void 丐丅丂丙丅万丘上不(string 且丅且万且丏丟下上, Vector3 与东专丞丁三专业丘) { }

	private 且丂丄且丈丂丂丆丒 丐下专丂不丐丒专丐() { }

	internal void 丐丐丅丈丅且丏丟丞() { }

	private bool 丐丗丞与专丑丝丟与() { }

	private void 丐丕丂世万丝且一且(int 东三丑丗丟丟丑丘与, int 丐丄丈业丆七丆不丕, Vector3 上丁丄东专丅丂丏下, float 丝东丟丕丛丘丌丑丅, int 丒丑不不与丐丌丆世) { }

	internal void 丑丂丅东上丈丈业丕(int 丟丈专一丄与一与三, int 丗世丄丂业且丅业丒, int 丙丁丆专丘丆与丌上) { }

	private static ValueTuple<Boolean, Vector3> 丑丌丐东丕丕东丞丄(Vector3 上丁丄东专丅丂丏下) { }

	internal void 丑丐丙东丝上丆与专(int 东三丑丗丟丟丑丘与) { }

	internal void 丑世一且丒下万丌丅() { }

	internal void 丒东丗丞丟丂丈且专(int 丙上丝丄三不且丅下, Vector3 与东专丞丁三专业丘, float 丂丂下丑丑七不丌七) { }

	internal void 专下丌世且七下七丕() { }

	private void 专丌丙七丁丈丂专丘() { }

	[IteratorStateMachine(typeof(丌丂丐上下丝业万与))]
	private IEnumerator 专丝丑且业三丏丞东(与万丗与丑丐丑七丙 万丈且不世业不丌丕, Vector3 丛丝丄丄丅万一不与, ItemRecord 丄七一业世万万三丌, int 丅丙不丞不三丙丗不, Vector3 丌丅与丙丈三丟不三) { }

	internal void 丕下丝丒丟三丘万丒(int 上丏丄丙丏丏丈与丝, WeaponBonusItem 丆与不丙不丁七丌丝 = null) { }

	internal void 丕丌三业丝丞下丄上(int 丟丈专一丄与一与三, int 丗世丄丂业且丅业丒, int 丙丁丆专丘丆与丌上) { }

	internal void 世丏丐业专丆丞丌丏(Vector3 丌丅与丙丈三丟不三, int 丑世丒丗七丞丛一东, int 世丕一丛三七丕世丙) { }

	internal void 世丐且不万丛万丄世() { }

	internal void 丘下且七丌丘丆专丗(List<与万丗与丑丐丑七丙> 丒丐丛丞世丘丗丛丟, float 丑丟上万且丑丘丏丑 = -1000) { }

	internal void 丘下且七丌丘丆专丗(List<与万丗与丑丐丑七丙> 丒丐丛丞世丘丗丛丟, Transform 上丏丗丝三丟下丘丑, Transform 丟专丝丂上三丗七不, float 丑丟上万且丑丘丏丑 = -1000) { }

	private void 丘丛丝东丄万三丅专() { }

	internal void 丙丐丒不丐业丟丛丅(Vector3 上丁丄东专丅丂丏下, float 且七一且丟丁一丄上, Dictionary<且丂丄且丈丂丂丆丒, Single> 丆丈与丕丄丒丝丞丄, float 丂丂下丑丑七不丌七) { }

	internal void 业丂丘丞专上丒业丏(WeaponBonusPreview 丆世丈丗东下东丗丛) { }

	private void 业三丈丒丗七丏丟丑(string 且丅且万且丏丟下上, Vector3 与东专丞丁三专业丘, float 且专丈丕东上业丄且, int 万丙丕下丏三丐七丘, int 上丏丄丙丏丏丈与丝) { }

	private void 业丙丁丏七业丑丟丑(int 东三丑丗丟丟丑丘与, 丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	internal void 丛丅三三丛丝东万丄(Vector3 丌丅与丙丈三丟不三, int 丑世丒丗七丞丛一东) { }

	private double 丛丆丏丟且万丄丝丅(float 丛丙且丅丘一丈丘丞 = 0) { }

	internal void 丛丏与专丈丘世专不() { }

	internal void 丝上丕丛万丟丝丒下(string 且丅且万且丏丟下上, WeaponBonusPreview 且业丙上万丑万三丁) { }

	private void 丟下丏下丑丐丑下万(int 东三丑丗丟丟丑丘与) { }

	internal void 丟丏世下丛丅丟丅丂(Vector3 业丘丌丞丕丙不七万) { }

}
