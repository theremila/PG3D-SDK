//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class PickupItemSyncer : MonoBehaviour, 丌三业丗丞与丕下丅
{
	private const float 丒世不且世丕丕不丝; //Field offset: 0x0
	public bool IsWaitingForPickupInit; //Field offset: 0x28

	public PickupItemSyncer() { }

	public void AskForPickupItemSpawnTimes() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public void OnJoinedRoom() { }

	public void OnPhotonPlayerConnected(丐下丏丘三丙上三三 业下丈且上丑丏丏上) { }

	[业丟世丏丈丆东丐丒]
	internal void PickupItemInit(double 专丞丆三上丈丒丝丏, Single[] 专上上丌丟丄丗丞丆) { }

	[业丟世丏丈丆东丐丒]
	internal void RequestForPickupItems(业且东丕三丁丟与世 专三丛丈丈丕丆丗专) { }

	[Obsolete("Use RequestForPickupItems(PhotonMessageInfo msgInfo) with corrected typing instead.")]
	[业丟世丏丈丆东丐丒]
	internal void RequestForPickupTimes(业且东丕三丁丟与世 专三丛丈丈丕丆丗专) { }

	private void 七世丙丞丏专不上三(丐下丏丘三丙上三三 三丁与世东上丗丗丕) { }

}
