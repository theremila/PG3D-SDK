//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class PickupItemSyncer : MonoBehaviour, 三上丏丆东丙下丂丐
{
	private const float 丂世丞下万世丒丁与; //Field offset: 0x0
	public bool IsWaitingForPickupInit; //Field offset: 0x28

	public PickupItemSyncer() { }

	public void AskForPickupItemSpawnTimes() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	public void OnJoinedRoom() { }

	public void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 且三丄东丗丝丟丆丌) { }

	[丗不丐丟一丏一专万]
	internal void PickupItemInit(double 且丁上丗专上丝丗丑, Single[] 一丘丏业丒丂丁丙丑) { }

	[丗不丐丟一丏一专万]
	internal void RequestForPickupItems(丙专三丏丌丒业一且 丒专下丝丄丛丈七丟) { }

	[Obsolete("Use RequestForPickupItems(PhotonMessageInfo msgInfo) with corrected typing instead.")]
	[丗不丐丟一丏一专万]
	internal void RequestForPickupTimes(丙专三丏丌丒业一且 丒专下丝丄丛丈七丟) { }

	private void 一丑丐丕东丂丅丏丝(丆与丘万丌丒丒丌丁 丅丂万丁业业丒且丑) { }

}
