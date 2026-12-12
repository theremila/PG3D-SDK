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
	private int 丈专丗万业下丒丂下; //Field offset: 0x68
	[CompilerGenerated]
	private Action<Int32> 丅丛丈世丕专丏丄专; //Field offset: 0x70
	[CompilerGenerated]
	private Action<Boolean> 丝丟下丙丒丐丌专丆; //Field offset: 0x78
	private bool 丄东丁丌世丘丑丝丅; //Field offset: 0x80
	[CompilerGenerated]
	private Action<Int32> 一丗丙丁丄丗且丗丕; //Field offset: 0x88
	private int 丕七丛丗一丘丗丈一; //Field offset: 0x90

	public event Action<Int32> 一丗丙丁丄丗且丗丕
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public event Action<Int32> 丅丛丈世丕专丏丄专
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<Boolean> 丝丟下丙丒丐丌专丆
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal DamageableObject 丆丌万上丌与与丕丑
	{
		internal get { } //Length: 5
	}

	public int 且丒一丏丌丆丟万丄
	{
		 get { } //Length: 7
	}

	internal int 东三一七丆世丗且丌
	{
		internal get { } //Length: 4
	}

	public FortDamageableGenerator() { }

	[CompilerGenerated]
	public void add_OnChangeMobCount(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_OnChangePlayerCount(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_OnEnterMyPlayer(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	private void Awake() { }

	public int get_NearCountEnemy() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void remove_OnChangeMobCount(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_OnChangePlayerCount(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_OnEnterMyPlayer(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	private void Update() { }

	internal DamageableObject 丂丌丕丘丟三三丟丒() { }

	private void 丏业丒与丒丝丅丟东() { }

	internal bool 丐世上业丏丏丁丛且() { }

	internal int 专丏东丏丑丌一丙不() { }

	private void 丕丏丏丙专丌丏且下() { }

	private void 丝丄丟丂三专三丗上() { }

}
