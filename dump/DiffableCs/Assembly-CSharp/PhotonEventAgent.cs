//Type is in global namespace

public sealed class PhotonEventAgent : MonoBehaviour
{
	internal class EventObject
	{
		public PhotonEventBehaviour eventObject; //Field offset: 0x10
		public byte networkID; //Field offset: 0x18

		public EventObject() { }

	}

	public List<EventObject> eventObjects; //Field offset: 0x20
	public Dictionary<Byte, PhotonEventBehaviour> eventBehaviourByID; //Field offset: 0x28
	public byte eventCode; //Field offset: 0x30
	private Object[] 丕丕且丘与万丛丈丒; //Field offset: 0x38
	private Int32[] 丝专丛丕丞丟丅丏丅; //Field offset: 0x40

	public PhotonEventAgent() { }

	internal void Awake() { }

	internal void OnDestroy() { }

	internal void 且丒丒丈专丑丁丈丅(byte 丅丕三三丞一丈丝丗, byte 丂七东丐下丗东丁丄, ReceiverGroup 丈丙丟丟丏三世丄东, bool 一上上丑丄丛丆丂上, bool 丈不丏下七丞丗丌丅, Object[] 丑丆专丗丝丙一丝业) { }

	internal void 且丒丒丈专丑丁丈丅(byte 丅丕三三丞一丈丝丗, byte 丂七东丐下丗东丁丄, 丆与丘万丌丒丒丌丁 下丑丞丛丛丏世丐丆, bool 丈不丏下七丞丗丌丅, Object[] 丑丆专丗丝丙一丝业) { }

	private void 丙业丁一东七丒且丙() { }

	private void 丝业丈丑专上七丝丟(byte 业丐丗与丝丅丂丟丌, object 且丒丒且丛丐丈丘不, int 世丑丙专东世七丑丘) { }

}
