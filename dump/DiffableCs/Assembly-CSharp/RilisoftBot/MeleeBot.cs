namespace RilisoftBot;

internal class MeleeBot : BaseBot, 东丂丄丂上丕丝世丝, 丏专丙丂一不丟丙且
{
	private float 丙万丑丌且丁丙丑世; //Field offset: 0x328
	[Header("Melee damage settings")]
	public float timeToTakeDamage; //Field offset: 0x32C

	public override float 丌丛且东一丝丏丏丝
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public MeleeBot() { }

	public virtual bool CheckEnemyInAttackZone(float 丑丙丝专丏丏世七三) { }

	public float CheckTimeToTakeDamage() { }

	public override float get_p_timeToTakeDamage() { }

	public override void set_p_timeToTakeDamage(float 丞丟丙丅下万丒丙七) { }

	protected virtual void 上上与丛专丏丒丆业() { }

}
