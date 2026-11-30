//Type is in global namespace

internal sealed class FortDamageableGenerator : PGBehaviour
{
	[SerializeField]
	private DamageableObject _damageableObject; //Field offset: 0x50
	[FormerlySerializedAs("_isInside")]
	[SerializeField]
	private BaseIsInside _isInsidePlayer; //Field offset: 0x58
	[SerializeField]
	private BaseIsInside _isInsideFortObject; //Field offset: 0x60
	private int 世丒下业东七丕与丗; //Field offset: 0x68
	[CompilerGenerated]
	private Action<Int32> 丂丞与上不丙丅与丄; //Field offset: 0x70
	[CompilerGenerated]
	private Action<Boolean> 丏且丝丝下丘世不丕; //Field offset: 0x78
	private bool 上专丝丈专上丝丙东; //Field offset: 0x80
	[CompilerGenerated]
	private Action<Int32> 上丘丁丅业丂丙丘一; //Field offset: 0x88
	private int 丄丄丂丕丙丂丆丅丆; //Field offset: 0x90

	public event Action<Int32> 丂丞与上不丙丅与丄
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<Int32> 上丘丁丅业丂丙丘一
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public event Action<Boolean> 丏且丝丝下丘世不丕
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal DamageableObject 七丛丁丅丛不且东且
	{
		internal get { } //Length: 5
	}

	public int 丞丈丁与丅与丅业丅
	{
		 get { } //Length: 7
	}

	internal int 丞三丙丆丁丐丛丅与
	{
		internal get { } //Length: 4
	}

	public FortDamageableGenerator() { }

	[CompilerGenerated]
	public void add_OnChangeMobCount(Action<Int32> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_OnChangePlayerCount(Action<Int32> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_OnEnterMyPlayer(Action<Boolean> 丞丟丟上七丗不下丐) { }

	private void Awake() { }

	public int get_NearCountEnemy() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void remove_OnChangeMobCount(Action<Int32> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_OnChangePlayerCount(Action<Int32> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_OnEnterMyPlayer(Action<Boolean> 丞丟丟上七丗不下丐) { }

	private void Update() { }

	internal DamageableObject 丅且一丑丐丌丈世与() { }

	private void 万与丟丄丟不一与丝() { }

	internal bool 上且东世业万且丟丕() { }

	private void 下丘丈不丆东业丏万() { }

	internal int 丕丗丙丒业东下万丘() { }

	private void 世丕万三丕丄丘专不() { }

}
