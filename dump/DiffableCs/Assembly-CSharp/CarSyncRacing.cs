//Type is in global namespace

internal class CarSyncRacing : VTableHolder, 丌三业丗丞与丕下丅
{
	private bool 丄下且丕丌丛丞丝丘; //Field offset: 0x30
	[SerializeField]
	private VehicleEngine m_car; //Field offset: 0x38
	[SerializeField]
	private Transform m_Transorm; //Field offset: 0x40
	private Vector3 丞三丌万丘丙七丄丙; //Field offset: 0x48
	private Vector3 丂丒丄丑丈一丝且一; //Field offset: 0x54
	public PhotonView photonView; //Field offset: 0x60
	private Vector3 丌丅与丙丈三丟不三; //Field offset: 0x68
	private Quaternion 下上丑丝丘丌且丈不; //Field offset: 0x74
	private float 丞上一丑专一丟丁丏; //Field offset: 0x84
	internal bool 丗上不丈丁上丗丝业; //Field offset: 0x88
	[SerializeField]
	private VehicleController vehicleController; //Field offset: 0x90
	public float correctionCoefVelocity; //Field offset: 0x98
	public float carSpeedCorrection; //Field offset: 0x9C
	public float correctionTime; //Field offset: 0xA0

	internal CarSyncRacing() { }

	private void Awake() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public void OnPhotonPlayerConnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	internal void OnPhotonSerializeView(丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗, 业且东丕三丁丟与世 丄丞专且世丞丗丘万) { }

	private void 丟专丐丏丒丅与丏丁(Vector3 丞万一丅与丒丙丄丁, Vector3 与东专丞丁三专业丘, Quaternion 且专丈丕东上业丄且, bool 丆丗丛丞丒丗丕且万) { }

}
