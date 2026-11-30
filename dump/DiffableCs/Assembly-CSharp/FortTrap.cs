//Type is in global namespace

internal class FortTrap : FortEquipObject, 东与一丈丄丅丒丟丁
{
	public float destroyTime; //Field offset: 0xD8
	public GameObject trapObject; //Field offset: 0xE0
	protected int 三丅一一七丞丟丒下; //Field offset: 0xE8
	protected bool 丆下上丈丈丑与上三; //Field offset: 0xEC
	public float _timeEffect; //Field offset: 0xF0
	[CompilerGenerated]
	private int <丝上下丈丝丞丁丑丄>k__BackingField; //Field offset: 0xF4

	public override float 七丘世丙丗丑丟东丛
	{
		 get { } //Length: 7
	}

	public float 丅万丕丙上丟东不丒
	{
		 get { } //Length: 21
	}

	public float 丏丌丕丅专丗丌七专
	{
		 get { } //Length: 9
	}

	public override Transform 丑丛万专丌丙丘世丂
	{
		 get { } //Length: 35
	}

	public float 业丅丂不丕丒一丘丈
	{
		 get { } //Length: 21
	}

	public override int 业丑东东丌业丅丅丒
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override bool 东世丈丙且上丝丂丞
	{
		 get { } //Length: 3
	}

	public FortTrap() { }

	public virtual void Activate() { }

	public override void ApplyDamage(float 丙世上丂业万丅丝丛, 东与一丈丄丅丒丟丁 且丗三七不丁丝一丐, Collider 上丆与万丕丐丌丌丕, Vector3 丁丞丗丕丞下丒丌三, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙 = 0, string 丄万上丆与丘且一丆 = "", int 丐丙上丄东世丐七丘 = 0, 丑丁七丟东丙三一专 丐丐丐三专业专与丑 = null) { }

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

	public float GetGamePlayForBaseGamePlay(int 丄丙丟丄丝丞专丁丕, int 丝下丙丁丒下丛下丁) { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丟上七丗不下丐) { }

	private void Start() { }

	public override void StartDeactivate() { }

	public void Update() { }

	internal virtual void 一丑业丗丆专丁上丝(float 丌丒下一丐丙丛七丄, int 丝世上丁与丕不专丘 = 0, 且业丏与七丘东丝丞 世丙与丙丅东丝下丈 = 0) { }

}
