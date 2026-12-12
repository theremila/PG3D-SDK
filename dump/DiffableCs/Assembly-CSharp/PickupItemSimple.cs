//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class PickupItemSimple : MonoBehaviour, 丌三业丗丞与丕下丅
{
	public float SecondsBeforeRespawn; //Field offset: 0x28
	public bool PickupOnCollide; //Field offset: 0x2C
	public bool SentPickup; //Field offset: 0x2D

	public PickupItemSimple() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public void OnTriggerEnter(Collider 丙丁不下下丅东丄三) { }

	public void Pickup() { }

	[业丟世丏丈丆东丐丒]
	internal void PunPickupSimple(业且东丕三丁丟与世 专三丛丈丈丕丆丗专) { }

	public void RespawnAfter() { }

}
