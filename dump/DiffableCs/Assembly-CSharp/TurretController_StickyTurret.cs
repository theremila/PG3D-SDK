//Type is in global namespace

internal sealed class TurretController_StickyTurret : TurretController_Tower
{
	[Header("Sticky turret special params")]
	[SerializeField]
	private Transform rotateObject; //Field offset: 0x1F8
	[SerializeField]
	private Transform movementObject; //Field offset: 0x200
	[SerializeField]
	private Transform dublicateTower; //Field offset: 0x208
	[SerializeField]
	private float radiusDetectForPlacement; //Field offset: 0x210
	[SerializeField]
	private Transform aimObject; //Field offset: 0x218
	[SerializeField]
	private float deltaDistance; //Field offset: 0x220
	[SerializeField]
	private Transform[] rayGroundPoints; //Field offset: 0x228
	[SerializeField]
	private StickyTurretShot stickyTurretShot; //Field offset: 0x230
	private bool 上丄丘世丙丄一专万; //Field offset: 0x238
	private 东与一丈丄丅丒丟丁 上丑丆丏下丛丗丁专; //Field offset: 0x240
	[SerializeField]
	private SelfExplosionComponent selfExplosion; //Field offset: 0x248
	private bool 与世丙丒丑下丑丌丛; //Field offset: 0x250
	[SerializeField]
	private float deltaRotateSpeed; //Field offset: 0x254

	public TurretController_StickyTurret() { }

	public virtual void StartTurret() { }

	protected virtual void 七丛一丒且丐丕丄丁(Quaternion 丞与丘丈丈丗丌丟丑) { }

	private void 上丈且丞丙丟且丙丕() { }

	private bool 丐丘丒上丂世业丗丆() { }

	private float 丑万丛丁丘万丗丘丒(float 丂丈专下丟丈丛一下, float 与丏东业丐专上丂不) { }

	protected virtual void 丑下丘业丐丑丈丑丂() { }

	protected virtual void 丗丈下丒三丟丗丙丆() { }

	protected virtual void 业丛丏丂丏丆丕上上() { }

	protected virtual void 东丞丗专丐七丞东丂() { }

	private void 丞丑丏丄丘丈丆七丌(bool 专丞丂业丕丄丈丘丄) { }

	protected virtual void 丟丗丁丒丑一丏丟不() { }

}
