//Type is in global namespace

internal abstract class BaseEquipmentController : MonoBehaviour, 丌三业丗丞与丕下丅
{
	public PhotonView photonView; //Field offset: 0x20
	public FortEquipObject[] equipObjects; //Field offset: 0x28
	public float distanceMultupler; //Field offset: 0x30

	protected BaseEquipmentController() { }

	public FortEquipObject GetEquipmentByID(byte 三丄丛丛丌丂三丂丏) { }

	public PhotonView GetPhotonView() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public void SendDamageRPC(FortEquipObject 丁三一与丘丒丕丛丕, float 丛东丁业丅一东七丐, int 且丝下丈丕丁丌丆丙, 丆七丂不万万丆与下 丌丞万与丕东万丁丂) { }

	public void SendRemoveTargetRPC(FortEquipObject 丁三一与丘丒丕丛丕, int 七丛丆且丙丟丈丁东, byte 丒丟丂世万丅与一丑) { }

	public void SendSetDestinationRPC(FortEquipObject 丁三一与丘丒丕丛丕, Vector3 丆丝业七丂丂丄丌一, float 丛丞丌一丒且丑丛丈) { }

	public void SendSetTargetRPC(FortEquipObject 丁三一与丘丒丕丛丕, int 七丛丆且丙丟丈丁东, byte 丒丟丂世万丅与一丑) { }

	public void SendShotArtilleryRPC(FortEquipObject 丁三一与丘丒丕丛丕, Vector2[] 专万丈丑下上且一丈) { }

	public void SendShotArtilleryRPC(FortEquipObject 丁三一与丘丒丕丛丕, Vector2[] 专万丈丑下上且一丈, float 专且下业丞丟丝且丛) { }

	public void SendShotRPC(FortEquipObject 丁三一与丘丒丕丛丕, double 丐与丄丞丛丏丕丆丐) { }

	public void SendShotRPC(FortEquipObject 丁三一与丘丒丕丛丕, double 丐与丄丞丛丏丕丆丐, 丐下丏丘三丙上三三 上世业且丁丝且丆丘) { }

	public void SendShotRPC(FortEquipObject 丁三一与丘丒丕丛丕) { }

	public void SendShotTargets(FortEquipObject 丁三一与丘丒丕丛丕, Int32[] 丐与丙丒丑业丏且丝, Byte[] 丂丗丅不万世丏丄且) { }

	private void Update() { }

	private void 七下专丒丞世丏一丞(byte 丙丐东万下丘七上下, int 万丒丁丒东下一丁丑, byte 丒丟丂世万丅与一丑) { }

	protected override void 上七丒东丑丁一丑丌() { }

	private void 丌与丒丑丌丐不丟丁(byte 丙丐东万下丘七上下, float 丛东丁业丅一东七丐, int 东上丝丌丛丞专丏东) { }

	private void 丌与丒丑丌丐不丟丁(byte 丙丐东万下丘七上下, float 丛东丁业丅一东七丐, int 东上丝丌丛丞专丏东, int 丌丞万与丕东万丁丂) { }

	private void 与丂三丌丕东丈丘丘(byte 丙丐东万下丘七上下) { }

	private void 与丂三丌丕东丈丘丘(byte 丙丐东万下丘七上下, Int32[] 丐与丙丒丑业丏且丝, Byte[] 丂丗丅不万世丏丄且) { }

	private void 与丂三丌丕东丈丘丘(byte 丙丐东万下丘七上下, double 丐与丄丞丛丏丕丆丐) { }

	private void 丏丕丆丁万丐丞且三(byte 丙丐东万下丘七上下, int 万丒丁丒东下一丁丑, byte 丒丟丂世万丅与一丑) { }

	protected abstract void 丐丟丗丄丂丘丏丗丌(float 丛世丕一丝且下丂东, Single[] 万丏丌业东丈丏丅丗, Single[] 丌且丛丒不丅不世丝) { }

	private void 专下与丞丞丂下七丟(byte 丙丐东万下丘七上下, Vector2[] 专万丈丑下上且一丈) { }

	private void 专下与丞丞丂下七丟(byte 丙丐东万下丘七上下, Vector2[] 专万丈丑下上且一丈, float 专且下业丞丟丝且丛) { }

	private void 丝丈上丝东且丞丘丈(byte 丙丐东万下丘七上下, Vector3 丁丆丞丒世一丂丐丄) { }

	private void 丝丈上丝东且丞丘丈(byte 丙丐东万下丘七上下, Vector3 丁丆丞丒世一丂丐丄, float 丛丞丌一丒且丑丛丈) { }

}
