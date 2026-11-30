namespace PickUpObjectSystem;

internal class PickUpObject : PGBehaviour, 丞丑丁与上东丗丝丌
{
	private int 下万丂丟丐丝丘丈三; //Field offset: 0x50
	private bool 丐丄丈丗丌东三丞且; //Field offset: 0x54
	protected WeaponSounds 丑业丙丕专丂丙丐丞; //Field offset: 0x58
	protected bool 丌七丙丌丅丙丌下丆; //Field offset: 0x60
	private bool 业丁丘丅且东丂丄丟; //Field offset: 0x61
	internal BasePickUpTrigger 丆丘丒丂丌丂七丒丐; //Field offset: 0x68
	internal List<东丒世业万下丁下万> 东丗世万丝丏与下丞; //Field offset: 0x70
	protected 丘丂上丒与丂与不东 上丁专丞丆丛七丝专; //Field offset: 0x78

	public override bool 丂丕不丒丂万丂东丅
	{
		 get { } //Length: 5
	}

	public override 业丌丂丐丐丛丕不丑 上丑上丟丏七丈丒丕
	{
		 get { } //Length: 27
	}

	internal 丘丂上丒与丂与不东 丐丟丝丝一丗丝丗丐
	{
		internal get { } //Length: 5
	}

	internal int 业丈丝丞下丄丏上不
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	public PickUpObject() { }

	public override void AddToPlayer() { }

	public override bool AlreadyHaveThisWeapon() { }

	public bool AlreadyHaveThisWeaponWithMaxAmmo() { }

	public override bool get_IsPlayerInsideAutoPickUpArea() { }

	public override 业丌丂丐丐丛丕不丑 get_objectType() { }

	public override int GetCurrentAmmoInBackpack() { }

	public override int GetCurrentAmmoInClip() { }

	public override ItemRarity GetRarity() { }

	public override string GetWeaponName() { }

	public bool IsConsumable() { }

	public override bool IsGadget() { }

	private void OnDestroy() { }

	protected override void Update() { }

	private override Transform 一专丒丗丅丆丈一不() { }

	private void 七丏丆丙丗东丈丑七() { }

	internal int 丅专不丁丒丌丛丞丑() { }

	internal void 丅东丟业专丂且东业(int 三世丈丐丘不七东万) { }

	internal void 下丆上丆丘上丞丐丆(int 丞丟丟上七丗不下丐) { }

	protected void 丌丕丆七且丝丆丁丏() { }

	private void 丐丐一丗一且世丌与() { }

	private void 丐丗丅与丛东东七丒() { }

	internal 丘丂上丒与丂与不东 丘丗与业丙且万丒丘() { }

	internal void 东不丞东丂不丄不丕(string 丟丝万丏丟丑丈丗业, int 且丌丑丟丟一世不丙, 业丌丂丐丐丛丕不丑 上丑上丟丏七丈丒丕) { }

	internal void 东不丞东丂不丄不丕(string 丟丝万丏丟丑丈丗业, int 且丌丑丟丟一世不丙, int 丁丆万丂丁丌与三丄, 业丌丂丐丐丛丕不丑 上丑上丟丏七丈丒丕) { }

	internal void 丟丅丞与专丅丞万万(WeaponSounds 业丌业丂且丙丑丐丘) { }

}
