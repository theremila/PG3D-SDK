//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon View")]
public class PhotonView : MonoBehaviour
{
	public int ownerId; //Field offset: 0x28
	public byte group; //Field offset: 0x2C
	protected private bool 丐丟不与丏丞业丅三; //Field offset: 0x2D
	public bool OwnerShipWasTransfered; //Field offset: 0x2E
	public int prefixBackup; //Field offset: 0x30
	internal Object[] 丆业万东且丒丙丄且; //Field offset: 0x38
	protected private Object[] 东丑丝丐丒丛丛丛丕; //Field offset: 0x40
	protected private Object[] 丞业上上万丒丅丑东; //Field offset: 0x48
	public ViewSynchronization synchronization; //Field offset: 0x50
	public OnSerializeTransform onSerializeTransformOption; //Field offset: 0x54
	public OnSerializeRigidBody onSerializeRigidBodyOption; //Field offset: 0x58
	public OwnershipOption ownershipTransfer; //Field offset: 0x5C
	public List<Component> ObservedComponents; //Field offset: 0x60
	private Dictionary<Component, MethodInfo> 丒丟且丆丕丅业万不; //Field offset: 0x68
	[SerializeField]
	private int viewIdField; //Field offset: 0x70
	public int instantiationId; //Field offset: 0x74
	public int currentMasterID; //Field offset: 0x78
	protected private bool 丛丈丕三丛专丏丂丆; //Field offset: 0x7C
	[SerializeField]
	protected private bool isRuntimeInstantiated; //Field offset: 0x7D
	protected private bool 万下丘丐丕丟下丐东; //Field offset: 0x7E
	internal 丌三业丗丞与丕下丅[] 与丒一丈丝丄丂丘三; //Field offset: 0x80
	private MethodInfo 丒世丟丙丘七丒丗且; //Field offset: 0x88
	private bool 三丛丒丄世业且世与; //Field offset: 0x90

	public Object[] 丂三丛三专七专丌丑
	{
		 get { } //Length: 132
		 set { } //Length: 13
	}

	public int 七丛丆且丙丟丈丁东
	{
		 get { } //Length: 4
		 set { } //Length: 185
	}

	public int 丆丞丐丌丄丈专丏东
	{
		 get { } //Length: 146
		 set { } //Length: 4
	}

	public 丐下丏丘三丙上三三 万丙丕下丏三丐七丘
	{
		 get { } //Length: 10
	}

	public bool 三专丆万世丘专上与
	{
		 get { } //Length: 147
	}

	public bool 丐万三丝万东丌且业
	{
		 get { } //Length: 86
	}

	public int 丐丝丞业丄专丕丟丘
	{
		 get { } //Length: 81
	}

	public bool 丘丌三丝丆丙一专丈
	{
		 get { } //Length: 279
	}

	public int 丘丑丂丕专丟丐丞丈
	{
		 get { } //Length: 4
	}

	public PhotonView() { }

	protected private void Awake() { }

	public void DeserializeView(丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗, 业且东丕三丁丟与世 丄丞专且世丞丗丘万) { }

	public static PhotonView Find(int 七丛丆且丙丟丈丁东) { }

	public static PhotonView Get(GameObject 且丌且丞丐丄丑丆丈) { }

	public static PhotonView Get(Component 丛一丞丏三丌丙丛丞) { }

	public int get_CreatorActorNr() { }

	public Object[] get_instantiationData() { }

	public bool get_isMine() { }

	public bool get_isOwnerActive() { }

	public bool get_isSceneView() { }

	public 丐下丏丘三丙上三三 get_owner() { }

	public int get_OwnerActorNr() { }

	public int get_prefix() { }

	public int get_viewID() { }

	protected private void OnDestroy() { }

	public void OnMasterClientSwitched(丐下丏丘三丙上三三 丂丗万丆七三丗东丟) { }

	public void RefreshRpcMonoBehaviourCache() { }

	public void RequestOwnership() { }

	public void SerializeView(丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗, 业且东丕三丁丟与世 丄丞专且世丞丗丘万) { }

	public void set_instantiationData(Object[] 丞丟丙丅下万丒丙七) { }

	public void set_prefix(int 丞丟丙丅下万丒丙七) { }

	public void set_viewID(int 丞丟丙丅下万丒丙七) { }

	public virtual string ToString() { }

	public void TransferOwnership(int 且丕丞三业万七丐七) { }

	public void TransferOwnership(丐下丏丘三丙上三三 丝丁丝丌一上万世丅) { }

	internal void 丁不专丘一一三丌丙(丗专业上丛专且且下 丏丑与东丁丘万三不, PhotonTargets 上世业且丁丝且丆丘, bool 丙丝丈丟三万丟且且, Object[] 万丈且不世业不丌丕) { }

	internal void 丁不专丘一一三丌丙(丗专业上丛专且且下 丏丑与东丁丘万三不, 丐下丏丘三丙上三三 三丁与世东上丗丗丕, bool 丙丝丈丟三万丟且且, Object[] 万丈且不世业不丌丕) { }

	protected private void 丂下且业丌丁丟丛丙(Component 丛一丞丏三丌丙丛丞, 丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗, 业且东丕三丁丟与世 丄丞专且世丞丗丘万) { }

	internal void 七七丌丕丙丗世一丐(丗专业上丛专且且下 丏丑与东丁丘万三不, PhotonTargets 上世业且丁丝且丆丘, Object[] 万丈且不世业不丌丕) { }

	internal void 七七丌丕丙丗世一丐(丗专业上丛专且且下 丏丑与东丁丘万三不, 丐下丏丘三丙上三三 三丁与世东上丗丗丕, Object[] 万丈且不世业不丌丕) { }

	protected private void 丐三丏丘丘丒与且丄(Component 丛一丞丏三丌丙丛丞, 丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗, 业且东丕三丁丟与世 丄丞专且世丞丗丘万) { }

	protected private void 世丂丛丅丕丑不东丆(Component 丛一丞丏三丌丙丛丞, 丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗, 业且东丕三丁丟与世 丄丞专且世丞丗丘万) { }

}
