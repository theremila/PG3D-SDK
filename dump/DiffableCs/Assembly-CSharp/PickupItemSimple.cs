//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class PickupItemSimple : MonoBehaviour, 三上丏丆东丙下丂丐
{
	public float SecondsBeforeRespawn; //Field offset: 0x28
	public bool PickupOnCollide; //Field offset: 0x2C
	public bool SentPickup; //Field offset: 0x2D

	public PickupItemSimple() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	public void OnTriggerEnter(Collider 东丙丘丘万七且专丗) { }

	public void Pickup() { }

	[丗不丐丟一丏一专万]
	internal void PunPickupSimple(丙专三丏丌丒业一且 丒专下丝丄丛丈七丟) { }

	public void RespawnAfter() { }

}
