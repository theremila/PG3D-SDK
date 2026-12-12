//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class PickupItem : MonoBehaviour, 业丅丌万下丞丁丅丅, 丌三业丗丞与丕下丅
{
	public static HashSet<PickupItem> DisabledPickupItems; //Field offset: 0x0
	public float SecondsBeforeRespawn; //Field offset: 0x28
	public bool PickupOnTrigger; //Field offset: 0x2C
	public bool PickupIsMine; //Field offset: 0x2D
	public MonoBehaviour OnPickedUpCall; //Field offset: 0x30
	public bool SentPickup; //Field offset: 0x38
	public double TimeOfRespawn; //Field offset: 0x40

	public int 七不丙丈丘上丟丞丗
	{
		 get { } //Length: 29
	}

	private static PickupItem() { }

	public PickupItem() { }

	public void Drop() { }

	public void Drop(Vector3 丂丕上上且丕上七丟) { }

	public int get_ViewID() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public override void OnPhotonSerializeView(丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗, 业且东丕三丁丟与世 丄丞专且世丞丗丘万) { }

	public void OnTriggerEnter(Collider 丙丁不下下丅东丄三) { }

	public void Pickup() { }

	[业丟世丏丈丆东丐丒]
	internal void PunPickup(业且东丕三丁丟与世 专三丛丈丈丕丆丗专) { }

	[业丟世丏丈丆东丐丒]
	internal void PunRespawn(Vector3 丌丅与丙丈三丟不三) { }

	[业丟世丏丈丆东丐丒]
	internal void PunRespawn() { }

	internal void 三世丂丆下丑丝丅丛(float 丆东三专下丛且丘三) { }

}
