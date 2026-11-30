//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class PickupItem : MonoBehaviour, 业丞专与丗丁不丏上, 三上丏丆东丙下丂丐
{
	public static HashSet<PickupItem> DisabledPickupItems; //Field offset: 0x0
	public float SecondsBeforeRespawn; //Field offset: 0x28
	public bool PickupOnTrigger; //Field offset: 0x2C
	public bool PickupIsMine; //Field offset: 0x2D
	public MonoBehaviour OnPickedUpCall; //Field offset: 0x30
	public bool SentPickup; //Field offset: 0x38
	public double TimeOfRespawn; //Field offset: 0x40

	public int 丂丛丑丏丑丝万丞丘
	{
		 get { } //Length: 29
	}

	private static PickupItem() { }

	public PickupItem() { }

	public void Drop() { }

	public void Drop(Vector3 丛丌丄且专丐丞七一) { }

	public int get_ViewID() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	public override void OnPhotonSerializeView(万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅, 丙专三丏丌丒业一且 世丐丗丙丙丒丒丏丄) { }

	public void OnTriggerEnter(Collider 东丙丘丘万七且专丗) { }

	public void Pickup() { }

	[丗不丐丟一丏一专万]
	internal void PunPickup(丙专三丏丌丒业一且 丒专下丝丄丛丈七丟) { }

	[丗不丐丟一丏一专万]
	internal void PunRespawn(Vector3 丝不丗丙丏丌万丌丂) { }

	[丗不丐丟一丏一专万]
	internal void PunRespawn() { }

	internal void 丗丑丌下丞业丞万专(float 业丂下七万东下丆丕) { }

}
