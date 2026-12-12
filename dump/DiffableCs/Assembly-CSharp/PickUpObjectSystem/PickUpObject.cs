namespace PickUpObjectSystem;

internal class PickUpObject : PGBehaviour, 专丂不丅丂丄与丄丙
{
	private int 下丕丆三丅丁丝丄丘; //Field offset: 0x50
	private bool 三专丄丞专丕且业丛; //Field offset: 0x54
	protected WeaponSounds 丂业丘丙专专上丛丞; //Field offset: 0x58
	protected bool 下丟与与丟下丄丌丄; //Field offset: 0x60
	private bool 上丁丝丈业丈与一丘; //Field offset: 0x61
	internal BasePickUpTrigger 与丑一一且上丆丙丏; //Field offset: 0x68
	internal List<丄丄丏与东一不丛世> 且下丄丆丙世丒丞丙; //Field offset: 0x70
	protected 业业七一丝下世三丒 下不丒三与丑丙万丒; //Field offset: 0x78

	internal int 丂丒丂丅丐丐东一丟
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	internal 业业七一丝下世三丒 丂丕丙丝丏三丙世且
	{
		internal get { } //Length: 5
	}

	public override 丘丟下专丞丁上一与 丆丐上丛丂丏丈东丅
	{
		 get { } //Length: 27
	}

	public override bool 万丆丐丗丆丐丄万下
	{
		 get { } //Length: 5
	}

	public PickUpObject() { }

	public override void AddToPlayer() { }

	public override bool AlreadyHaveThisWeapon() { }

	public bool AlreadyHaveThisWeaponWithMaxAmmo() { }

	public override bool get_IsPlayerInsideAutoPickUpArea() { }

	public override 丘丟下专丞丁上一与 get_objectType() { }

	public override int GetCurrentAmmoInBackpack() { }

	public override int GetCurrentAmmoInClip() { }

	public override ItemRarity GetRarity() { }

	public override string GetWeaponName() { }

	public bool IsConsumable() { }

	public override bool IsGadget() { }

	private void OnDestroy() { }

	protected override void Update() { }

	protected void 丂丒万世丄一不一丞() { }

	internal void 七一丂丑不丄丑世丆(int 丞丟丙丅下万丒丙七) { }

	internal 业业七一丝下世三丒 丄不丁丅与丗丟丁丘() { }

	internal void 丅丐不下专丂丞丅丗(int 丂丌万丞下一且丁丁) { }

	private void 万丒世丂三丝世下丝() { }

	private override Transform 与与七一丙丞下万丁() { }

	internal void 丒丗丕专一丅丟丕丝(WeaponSounds 丑丗丟上丕且丑丞丈) { }

	internal int 世与丗丌与丄丆一三() { }

	internal void 丝丞丄下丝且丞丙丒(string 三丄丛丛丌丂三丂丏, int 丗丟世下不不丂丄丁, 丘丟下专丞丁上一与 丆丐上丛丂丏丈东丅) { }

	internal void 丝丞丄下丝且丞丙丒(string 三丄丛丛丌丂三丂丏, int 丗丟世下不不丂丄丁, int 且丏东丄丕丁丅丝下, 丘丟下专丞丁上一与 丆丐上丛丂丏丈东丅) { }

	private void 丞且七丅丙丁丅不丅() { }

	private void 丟丒丈世丙世世七丌() { }

}
