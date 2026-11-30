//Type is in global namespace

internal sealed class TurretControllerScene_StreamLaser : TurretControllerScene_Tower
{
	private enum 专丏丘丛万丘与三丐 : int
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
	private 专丏丘丛万丘与三丐 丘丈丌世上丟下丏丐; //Field offset: 0x2C8
	private List<LineRenderer> 丈丛丒丏丙下下丄丂; //Field offset: 0x2D0
	private List<RayAndExplosionsStackItem> 万世业一丅丁丈丝一; //Field offset: 0x2D8
	private double 丗丌丐丛丗世丌丒业; //Field offset: 0x2E0
	private float 专与丞丑丗专一丛上; //Field offset: 0x2E8
	private float 与丞世不万且万丆丑; //Field offset: 0x2EC

	public TurretControllerScene_StreamLaser() { }

	public virtual void AttackTargetsRPC(double 丘丏不专专丁丘一丝) { }

	protected virtual void Awake() { }

	private void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public virtual void StartDeactivate(bool 东丁世不不万丑七专) { }

	protected virtual void Update() { }

	private void 一丄丘三七丏世丈上() { }

	private void 丁丅丞上丘丑下丌丈() { }

	private void 丏与且丈东丛丑丆丈() { }

	private void 丑东丂不业丞丐丄丑() { }

	private void 丒丈丛丑三丞三三与() { }

	protected virtual void 业丛丏丂丏丆丕上上() { }

	private void 丝丏专一一丛丌丑与() { }

}
