//Type is in global namespace

internal class FortGuardMob_RocketsLauncher : FortGuardMob
{
	[Header("RocketsLauncher")]
	[SerializeField]
	private Transform aimingPoint; //Field offset: 0x1D0
	[SerializeField]
	private Transform shotPoint; //Field offset: 0x1D8
	[SerializeField]
	private GameObject rocketPrefab; //Field offset: 0x1E0
	[SerializeField]
	private float rocketStartSpeed; //Field offset: 0x1E8
	[SerializeField]
	private float attackAdditionalRadius; //Field offset: 0x1EC

	public FortGuardMob_RocketsLauncher() { }

	public virtual bool IsCanAttackCurrentTarget() { }

	public virtual void Shot() { }

	private bool 丘丒丒丘丏不下丂七() { }

}
