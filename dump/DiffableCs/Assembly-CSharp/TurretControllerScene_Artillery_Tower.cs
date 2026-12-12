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
	private Quaternion 丞丆丁丒丒丒且上业; //Field offset: 0x29C
	private Quaternion 专万丑丁东丅且丛万; //Field offset: 0x2AC

	public TurretControllerScene_Artillery_Tower() { }

	protected virtual void LateUpdate() { }

	public virtual void ShotArtillery(Vector2[] 专万丈丑下上且一丈) { }

	protected virtual void Update() { }

	private float 一丈丟丌与三丑上丟(float 丛世上丒丁丕丁且一, float 不丐业七丆丙丞不丘) { }

	protected virtual void 三丟丟丄丅专与业丕() { }

	protected virtual void 上丟丂丏丕七七丏七() { }

	protected virtual void 不丘上不丄不东丘丅() { }

}
