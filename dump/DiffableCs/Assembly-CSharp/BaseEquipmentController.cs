//Type is in global namespace

internal abstract class BaseEquipmentController : MonoBehaviour, 三上丏丆东丙下丂丐
{
	public PhotonView photonView; //Field offset: 0x20
	public FortEquipObject[] equipObjects; //Field offset: 0x28
	public float distanceMultupler; //Field offset: 0x30

	protected BaseEquipmentController() { }

	public FortEquipObject GetEquipmentByID(byte 丟丝万丏丟丑丈丗业) { }

	public PhotonView GetPhotonView() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	public void SendDamageRPC(FortEquipObject 上丟七上丕下业专世, float 丙世上丂业万丅丝丛, int 丝世上丁与丕不专丘, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌) { }

	public void SendRemoveTargetRPC(FortEquipObject 上丟七上丕下业专世, int 丈万丞世丏丝东丅业, byte 且与丂业丁丂丑且丂) { }

	public void SendSetDestinationRPC(FortEquipObject 上丟七上丕下业专世, Vector3 丗业丁丌世业专一与, float 丛丌万不丌东丗专世) { }

	public void SendSetTargetRPC(FortEquipObject 上丟七上丕下业专世, int 丈万丞世丏丝东丅业, byte 且与丂业丁丂丑且丂) { }

	public void SendShotArtilleryRPC(FortEquipObject 上丟七上丕下业专世, Vector2[] 丛丄与且丞丗一丁丐) { }

	public void SendShotArtilleryRPC(FortEquipObject 上丟七上丕下业专世, Vector2[] 丛丄与且丞丗一丁丐, float 丈丞世业三丕丒丘三) { }

	public void SendShotRPC(FortEquipObject 上丟七上丕下业专世, double 丞丙丞丐万丄丈丗与) { }

	public void SendShotRPC(FortEquipObject 上丟七上丕下业专世, double 丞丙丞丐万丄丈丗与, 丆与丘万丌丒丒丌丁 下丑丞丛丛丏世丐丆) { }

	public void SendShotRPC(FortEquipObject 上丟七上丕下业专世) { }

	public void SendShotTargets(FortEquipObject 上丟七上丕下业专世, Int32[] 专丏丄万丂七丈万丝, Byte[] 丞丏丛丈丕业丏丒丈) { }

	private void Update() { }

	private void 一丑业丗丆专丁上丝(byte 丞一一与专丐丁一东, float 丙世上丂业万丅丝丛, int 一丙丂上丌丁丑丞丒) { }

	private void 一丑业丗丆专丁上丝(byte 丞一一与专丐丁一东, float 丙世上丂业万丅丝丛, int 一丙丂上丌丁丑丞丒, int 丙七丘专上丑丄丆丌) { }

	private void 七丞且丆东七且丗丒(byte 丞一一与专丐丁一东, int 一世丕丝丒上丒上下, byte 且与丂业丁丂丑且丂) { }

	protected override void 三丞丕丂丕业丛下丄() { }

	private void 上丗七丛丑丟丑丄丕(byte 丞一一与专丐丁一东, Vector2[] 丛丄与且丞丗一丁丐) { }

	private void 上丗七丛丑丟丑丄丕(byte 丞一一与专丐丁一东, Vector2[] 丛丄与且丞丗一丁丐, float 丈丞世业三丕丒丘三) { }

	private void 丗一不世丑且丅七七(byte 丞一一与专丐丁一东) { }

	private void 丗一不世丑且丅七七(byte 丞一一与专丐丁一东, Int32[] 专丏丄万丂七丈万丝, Byte[] 丞丏丛丈丕业丏丒丈) { }

	private void 丗一不世丑且丅七七(byte 丞一一与专丐丁一东, double 丞丙丞丐万丄丈丗与) { }

	private void 丕三丞下丘丞专丟丙(byte 丞一一与专丐丁一东, int 一世丕丝丒上丒上下, byte 且与丂业丁丂丑且丂) { }

	protected abstract void 东丙下丘下丐与下三(float 丞丕丅专丗七丐丟丛, Single[] 丄丞七世不一丘专丐, Single[] 上丌不丛一丙丆丟丙) { }

	private void 丝业七丙丑上丗业丏(byte 丞一一与专丐丁一东, Vector3 丛七丘丕三三下丐东) { }

	private void 丝业七丙丑上丗业丏(byte 丞一一与专丐丁一东, Vector3 丛七丘丕三三下丐东, float 丛丌万不丌东丗专世) { }

}
