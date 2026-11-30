//Type is in global namespace

internal sealed class BonusPickup : PGBehaviour
{
	internal enum 丈一丑丗世丏丗丁丝 : int
	{
		Health100 = 0,
		Armor100 = 1,
		Ammo = 2,
		Health50 = 3,
		Armor50 = 4,
	}

	public float firstSpawnTime; //Field offset: 0x50
	public float respawnTime; //Field offset: 0x54
	private float 上专七丙与丁丁丂业; //Field offset: 0x58
	[HideInInspector]
	public short myIndex; //Field offset: 0x5C
	private bool 丛与丏且三七丁且丑; //Field offset: 0x5E
	private PhotonView 丞万下且丄与上且丙; //Field offset: 0x60
	[HideInInspector]
	public bool isRespawning; //Field offset: 0x68
	[SerializeField]
	private Collider collider; //Field offset: 0x70
	[SerializeField]
	private GameObject meshObject; //Field offset: 0x78
	public 丈一丑丗世丏丗丁丝 myType; //Field offset: 0x80
	private AudioSource 下上且与世下丙万丘; //Field offset: 0x88

	public BonusPickup() { }

	private void Awake() { }

	public byte GetSyncTimeLeftToRespawn() { }

	private void OnTriggerEnter(Collider 东丙丘丘万七且专丗) { }

	public void PrepareObject(short 丏丛七专三丕丆世一) { }

	public void ResetState() { }

	public void SetSyncTimeLeftToRespawn(byte 下丁三丙且丒丄丁丛) { }

	private void Update() { }

	private void 丄与丐丞丐丈丗丑万() { }

	private void 下且丏七丄专丅丒丙(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private void 与丌丑业上丆专丘不() { }

	private void 专东丛东丗丛且下丁() { }

	internal void 且丅丟丅丞丌丙不丌() { }

	private void 业丒东丁丐丞丐丂丐(bool 丑丏丝业丈丂一丙上) { }

}
