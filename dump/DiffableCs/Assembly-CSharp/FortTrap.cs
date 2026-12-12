//Type is in global namespace

internal class FortTrap : FortEquipObject, 世一世丝三丅丗东丏
{
	public float destroyTime; //Field offset: 0xD8
	public GameObject trapObject; //Field offset: 0xE0
	protected int 丕丂丟丏东丘丄丏丛; //Field offset: 0xE8
	protected bool 三一万与丞丗东世丐; //Field offset: 0xEC
	public float _timeEffect; //Field offset: 0xF0
	[CompilerGenerated]
	private int <丆丙丒丒丌丝丛丘三>k__BackingField; //Field offset: 0xF4

	public override Transform 丂专丗丏丁丑丁东下
	{
		 get { } //Length: 35
	}

	public float 下丛丟丐丝丙且丆丕
	{
		 get { } //Length: 21
	}

	public override int 丐丏专专三丂丄且万
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public float 丗东丅丗丄世丙丅丌
	{
		 get { } //Length: 9
	}

	public override bool 业下不业丏丐专丂业
	{
		 get { } //Length: 3
	}

	public override float 丟丂丞业业下丅东不
	{
		 get { } //Length: 7
	}

	public float 丟业不丑丈丆丗丈丈
	{
		 get { } //Length: 21
	}

	public FortTrap() { }

	public virtual void Activate() { }

	public override void ApplyDamage(float 丛东丁业丅一东七丐, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐 = 0, string 一丐丅世丑丑丙丞且 = "", int 丕丂丗七丟七丌丙七 = 0, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	public void DeactivateDelayed() { }

	public override void DetectedTarget() { }

	public override void DetectTargets() { }

	public float get_detectRadius() { }

	public float get_effectRadius() { }

	public override bool get_isLivingTarget() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public float get_TimeEffect() { }

	public override Transform get_transform() { }

	public float GetGamePlayForBaseGamePlay(int 丅世丝下丐世丘上东, int 丑万专丟专东不业丈) { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 一丐丈世丐世丙丙一) { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丙丅下万丒丙七) { }

	private void Start() { }

	public override void StartDeactivate() { }

	public void Update() { }

	internal virtual void 丌与丒丑丌丐不丟丁(float 丒三丏下丕丆七丙万, int 且丝下丈丕丁丌丆丙 = 0, 丆七丂不万万丆与下 丁下丗丏丛丄万不下 = 0) { }

}
