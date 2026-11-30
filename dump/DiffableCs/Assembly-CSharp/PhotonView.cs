//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon View")]
public class PhotonView : MonoBehaviour
{
	public int ownerId; //Field offset: 0x28
	public byte group; //Field offset: 0x2C
	protected private bool 丅丅下丄丈下且业丌; //Field offset: 0x2D
	public bool OwnerShipWasTransfered; //Field offset: 0x2E
	public int prefixBackup; //Field offset: 0x30
	internal Object[] 丌三丁专丞丕丘下万; //Field offset: 0x38
	protected private Object[] 一上丞丄一丁世丝上; //Field offset: 0x40
	protected private Object[] 丗与丟丙丞丁三万丐; //Field offset: 0x48
	public ViewSynchronization synchronization; //Field offset: 0x50
	public OnSerializeTransform onSerializeTransformOption; //Field offset: 0x54
	public OnSerializeRigidBody onSerializeRigidBodyOption; //Field offset: 0x58
	public OwnershipOption ownershipTransfer; //Field offset: 0x5C
	public List<Component> ObservedComponents; //Field offset: 0x60
	private Dictionary<Component, MethodInfo> 丙丏丙丛丒东丏丁一; //Field offset: 0x68
	[SerializeField]
	private int viewIdField; //Field offset: 0x70
	public int instantiationId; //Field offset: 0x74
	public int currentMasterID; //Field offset: 0x78
	protected private bool 丙丏丂丁丟丈丈与不; //Field offset: 0x7C
	[SerializeField]
	protected private bool isRuntimeInstantiated; //Field offset: 0x7D
	protected private bool 丐丙三上丂丑且丝丝; //Field offset: 0x7E
	internal 三上丏丆东丙下丂丐[] 丅专一与上丕下丁且; //Field offset: 0x80
	private MethodInfo 丁丕业七业丐丕东丛; //Field offset: 0x88
	private bool 业丝丁且丏丐丈丙不; //Field offset: 0x90

	public int 丈万丞世丏丝东丅业
	{
		 get { } //Length: 4
		 set { } //Length: 185
	}

	public bool 丈丛丅万丌一丝丝与
	{
		 get { } //Length: 147
	}

	public int 丈东丞丈丘丘丂世丈
	{
		 get { } //Length: 4
	}

	public int 三七丆丒丛且三一丈
	{
		 get { } //Length: 81
	}

	public bool 丌丐上丟三丐丛丕丛
	{
		 get { } //Length: 279
	}

	public int 丑世上专丕东丏世专
	{
		 get { } //Length: 146
		 set { } //Length: 4
	}

	public bool 专且业三丆丙丁不丈
	{
		 get { } //Length: 86
	}

	public 丆与丘万丌丒丒丌丁 丛上上丕万丐三丘且
	{
		 get { } //Length: 10
	}

	public Object[] 丝与丁三丏专不三下
	{
		 get { } //Length: 132
		 set { } //Length: 13
	}

	public PhotonView() { }

	protected private void Awake() { }

	public void DeserializeView(万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅, 丙专三丏丌丒业一且 世丐丗丙丙丒丒丏丄) { }

	public static PhotonView Find(int 丈万丞世丏丝东丅业) { }

	public static PhotonView Get(GameObject 三东丈丙东丌丂下丄) { }

	public static PhotonView Get(Component 丙丙东丅丈丐丆丞与) { }

	public int get_CreatorActorNr() { }

	public Object[] get_instantiationData() { }

	public bool get_isMine() { }

	public bool get_isOwnerActive() { }

	public bool get_isSceneView() { }

	public 丆与丘万丌丒丒丌丁 get_owner() { }

	public int get_OwnerActorNr() { }

	public int get_prefix() { }

	public int get_viewID() { }

	protected private void OnDestroy() { }

	public void OnMasterClientSwitched(丆与丘万丌丒丒丌丁 丌丏与专不上丒丘丟) { }

	public void RefreshRpcMonoBehaviourCache() { }

	public void RequestOwnership() { }

	public void SerializeView(万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅, 丙专三丏丌丒业一且 世丐丗丙丙丒丒丏丄) { }

	public void set_instantiationData(Object[] 丞丟丟上七丗不下丐) { }

	public void set_prefix(int 丞丟丟上七丗不下丐) { }

	public void set_viewID(int 丞丟丟上七丗不下丐) { }

	public virtual string ToString() { }

	public void TransferOwnership(int 七丛丒丆丒丙三丝业) { }

	public void TransferOwnership(丆与丘万丌丒丒丌丁 丑一一下东丞丅丏东) { }

	protected private void 一丟七与专丑丆丏丙(Component 丙丙东丅丈丐丆丞与, 万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅, 丙专三丏丌丒业一且 世丐丗丙丙丒丒丏丄) { }

	protected private void 七丑丒丞丅丕丒丐丝(Component 丙丙东丅丈丐丆丞与, 万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅, 丙专三丏丌丒业一且 世丐丗丙丙丒丒丏丄) { }

	internal void 丏丕东丘世丐一丞丛(丁上且丏丕东丆丟不 丒丌不一万丒丛丈丈, PhotonTargets 下丑丞丛丛丏世丐丆, bool 专丒丙丆丁丕丞丕且, Object[] 丑丆专丗丝丙一丝业) { }

	internal void 丏丕东丘世丐一丞丛(丁上且丏丕东丆丟不 丒丌不一万丒丛丈丈, 丆与丘万丌丒丒丌丁 丅丂万丁业业丒且丑, bool 专丒丙丆丁丕丞丕且, Object[] 丑丆专丗丝丙一丝业) { }

	protected private void 丑丌丞一丈丑丑丝一(Component 丙丙东丅丈丐丆丞与, 万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅, 丙专三丏丌丒业一且 世丐丗丙丙丒丒丏丄) { }

	internal void 且丒丒丈专丑丁丈丅(丁上且丏丕东丆丟不 丒丌不一万丒丛丈丈, PhotonTargets 下丑丞丛丛丏世丐丆, Object[] 丑丆专丗丝丙一丝业) { }

	internal void 且丒丒丈专丑丁丈丅(丁上且丏丕东丆丟不 丒丌不一万丒丛丈丈, 丆与丘万丌丒丒丌丁 丅丂万丁业业丒且丑, Object[] 丑丆专丗丝丙一丝业) { }

}
