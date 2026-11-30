//Type is in global namespace

internal class TurretControllerScene_Artillery_Tower : TurretControllerScene_Artillery
{
	[Header("Tower settings")]
	[SerializeField]
	private Transform tower; //Field offset: 0x270
	[SerializeField]
	private Transform gun; //Field offset: 0x278
	[SerializeField]
	private float idleAlphaY; //Field offset: 0x280
	[SerializeField]
	private float idleRotateSpeedY; //Field offset: 0x284
	[SerializeField]
	private float maxDeltaRotateY; //Field offset: 0x288
	[SerializeField]
	private float idleGunXConstantAngle; //Field offset: 0x28C
	[SerializeField]
	private float idleRotateSpeedX; //Field offset: 0x290
	[SerializeField]
	private float speedRotateY; //Field offset: 0x294
	[SerializeField]
	private float speedRotateX; //Field offset: 0x298
	private Quaternion 与丛上丟丕丄丘丄丂; //Field offset: 0x29C
	private Quaternion 不丞下丗丑丁丛丝专; //Field offset: 0x2AC

	public TurretControllerScene_Artillery_Tower() { }

	protected virtual void LateUpdate() { }

	public virtual void ShotArtillery(Vector2[] 丛丄与且丞丗一丁丐) { }

	protected virtual void Update() { }

	private float 丑万丛丁丘万丗丘丒(float 丂丈专下丟丈丛一下, float 与丏东业丐专上丂不) { }

	protected virtual void 丑下丘业丐丑丈丑丂() { }

	protected virtual void 业丛丏丂丏丆丕上上() { }

	protected virtual void 丝一三东丈业专且丞() { }

}
