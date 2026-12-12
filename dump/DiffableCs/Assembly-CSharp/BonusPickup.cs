//Type is in global namespace

internal sealed class BonusPickup : PGBehaviour
{
	internal enum 丂丑丒不丝世丛丐丙 : int
	{
		Health100 = 0,
		Armor100 = 1,
		Ammo = 2,
		Health50 = 3,
		Armor50 = 4,
	}

	public float firstSpawnTime; //Field offset: 0x50
	public float respawnTime; //Field offset: 0x54
	private float 与业三丅丌世世东下; //Field offset: 0x58
	[HideInInspector]
	public short myIndex; //Field offset: 0x5C
	private bool 三丕不丄上丟丌三丕; //Field offset: 0x5E
	private PhotonView 世丄与丛丌丑且世业; //Field offset: 0x60
	[HideInInspector]
	public bool isRespawning; //Field offset: 0x68
	[SerializeField]
	private Collider collider; //Field offset: 0x70
	[SerializeField]
	private GameObject meshObject; //Field offset: 0x78
	public 丂丑丒不丝世丛丐丙 myType; //Field offset: 0x80
	private AudioSource 且东丝且丁上丗丄上; //Field offset: 0x88

	public BonusPickup() { }

	private void Awake() { }

	public byte GetSyncTimeLeftToRespawn() { }

	private void OnTriggerEnter(Collider 丙丁不下下丅东丄三) { }

	public void PrepareObject(short 东三丑丗丟丟丑丘与) { }

	public void ResetState() { }

	public void SetSyncTimeLeftToRespawn(byte 七丝丌丈世下丝三丈) { }

	private void Update() { }

	private void 万七丞丌丛世下丏下(bool 三丂丆丐丌丛东丆与) { }

	private void 下且丟丕丏丆万专丞() { }

	internal void 丌丄世丏下且丙丞丟() { }

	private void 丘万业丝丐丝丄丆丝() { }

	private void 丛丗且丒业丄丒七丕() { }

	private void 丞丏业专丐一万丏丁(Player_move_c 一丐丈世丐世丙丙一) { }

}
