namespace RilisoftBot;

internal sealed class MeleeShootBot : ShootingBot
{
	internal enum 与丞上东丕丛下丞专 : int
	{
		MeleeAndShoot = 0,
		MeleeAndShootAtTime = 1,
	}

	private string 丏上丒世七上专丙丂; //Field offset: 0x3D0
	[Header("Attack settings")]
	public 与丞上东丕丛下丞专 attackType; //Field offset: 0x3D8
	private bool 一丒丙业业东业丏丌; //Field offset: 0x3DC
	private bool 丒丗丁丑七丁且丙一; //Field offset: 0x3DD
	public float maxTimeToShoot; //Field offset: 0x3E0
	[Header("Melee damage settings")]
	public float meleeAttackDetect; //Field offset: 0x3E4
	public float meleeAttackDistance; //Field offset: 0x3E8
	public float meleeDamagePerHit; //Field offset: 0x3EC
	public float minTimeToShoot; //Field offset: 0x3F0
	private float 丅业万丘丑万专下万; //Field offset: 0x3F4
	private bool 万一丅丝且丗丛丘下; //Field offset: 0x3F8

	public MeleeShootBot() { }

	public virtual bool CheckEnemyInAttackZone(float 丑丙丝专丏丏世七三) { }

	public virtual void DelayShootAfterEvent(float 丝三丘丂丛丙专丛丏) { }

	protected virtual void 丆丙与丅丗丏一丞七() { }

	protected virtual void 上上与丛专丏丒丆业() { }

	protected virtual void 丐丄丑丆丆丝丒丒下(GameObject 上世业且丁丝且丆丘, bool 丛且丑丐上业业丑不 = false, float 丘丄丏丙丞三丝东丝 = 0, float 丄万不丞业丒丝一丞 = 2, float 下丁丁专丒万丘下丆 = 10) { }

	private string 专丄且丐专丁丘专七() { }

	private void 丗丆七丂丒下丝丒一(GameObject 上世业且丁丝且丆丘) { }

}
