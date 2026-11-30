namespace RilisoftBot;

internal sealed class MeleeShootBot : ShootingBot
{
	internal enum 丗丕三一丐丌丌丈世 : int
	{
		MeleeAndShoot = 0,
		MeleeAndShootAtTime = 1,
	}

	private string 七丒丗下丌丄且世下; //Field offset: 0x3D0
	[Header("Attack settings")]
	public 丗丕三一丐丌丌丈世 attackType; //Field offset: 0x3D8
	private bool 且丕下丘万东丝丞丘; //Field offset: 0x3DC
	private bool 且丌不丌丂丙东世七; //Field offset: 0x3DD
	public float maxTimeToShoot; //Field offset: 0x3E0
	[Header("Melee damage settings")]
	public float meleeAttackDetect; //Field offset: 0x3E4
	public float meleeAttackDistance; //Field offset: 0x3E8
	public float meleeDamagePerHit; //Field offset: 0x3EC
	public float minTimeToShoot; //Field offset: 0x3F0
	private float 东丁三丌专世丝万丕; //Field offset: 0x3F4
	private bool 丂丏丑丘业丟东且丁; //Field offset: 0x3F8

	public MeleeShootBot() { }

	public virtual bool CheckEnemyInAttackZone(float 世丒丑丗丐三世丐丞) { }

	public virtual void DelayShootAfterEvent(float 丘三丘万丐与丐丂丗) { }

	protected virtual void 丆丂丑丙丒丙丌不丅(GameObject 下丑丞丛丛丏世丐丆, bool 丑丑业下专丌世丐丞 = false, float 丘丐丂丂与与丆不上 = 0, float 丆丗丅丅三专东丅丒 = 2, float 丈上七丗丕下丙丗上 = 10) { }

	private void 丆且世且上丈一与丂(GameObject 下丑丞丛丛丏世丐丆) { }

	protected virtual void 丈丂丗丙丆丘万下三() { }

	private string 丌丏丑丝丁丐上丗业() { }

	protected virtual void 丕丈世丙专丙业与世() { }

}
