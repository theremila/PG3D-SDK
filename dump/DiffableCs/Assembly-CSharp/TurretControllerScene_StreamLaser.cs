//Type is in global namespace

internal sealed class TurretControllerScene_StreamLaser : TurretControllerScene_Tower
{
	private enum 丐世三上三一丌丟与 : int
	{
		None = 0,
		Search = 1,
		Shoot = 2,
		Cooldown = 3,
	}

	[Header("Laser settings")]
	[SerializeField]
	private AudioClip shotClip; //Field offset: 0x2A0
	[SerializeField]
	private ParticleSystem[] gunFlashes; //Field offset: 0x2A8
	[SerializeField]
	private string rayName; //Field offset: 0x2B0
	[SerializeField]
	private float _timeReload; //Field offset: 0x2B8
	[SerializeField]
	private float _timeActivateShootTurret; //Field offset: 0x2BC
	[SerializeField]
	private List<Transform> _listPointFromShoot; //Field offset: 0x2C0
	private 丐世三上三一丌丟与 丝不丅丅丕上七专丕; //Field offset: 0x2C8
	private List<LineRenderer> 丂丙丙丁世专与丏丆; //Field offset: 0x2D0
	private List<RayAndExplosionsStackItem> 专丌且世与丕上丝万; //Field offset: 0x2D8
	private double 丌东丟丈丞丏丏上丏; //Field offset: 0x2E0
	private float 专丕丟三丒丕丆丏丘; //Field offset: 0x2E8
	private float 上东丁不东不丙丅下; //Field offset: 0x2EC

	public TurretControllerScene_StreamLaser() { }

	public virtual void AttackTargetsRPC(double 丌七丂丟丝丑丕上不) { }

	protected virtual void Awake() { }

	private void OnPhotonPlayerConnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public virtual void StartDeactivate(bool 上丈丈丐丗不世且世) { }

	protected virtual void Update() { }

	private void 丂丆丑东丂丂业专万() { }

	private void 七万下且不丕世丅丘() { }

	protected virtual void 不丘上不丄不东丘丅() { }

	private void 专丅业一丄丝不一下() { }

	private void 专且三上世丑丙丐丂() { }

	private void 丗东丙丅下且世丕丞() { }

	private void 丙丅丛下丞不三万丐() { }

}
