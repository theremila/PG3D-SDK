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
	private Object[] 丘与丂丘丐万下世丄; //Field offset: 0x38
	private Int32[] 丗不丏三丏与丄万丗; //Field offset: 0x40

	public PhotonEventAgent() { }

	internal void Awake() { }

	internal void OnDestroy() { }

	internal void 七七丌丕丙丗世一丐(byte 万上丆丐丐丆丏丐丙, byte 丑丙不丕丘丛丂七丛, ReceiverGroup 丏下丂丆丘且东与世, bool 丁万丝上丈下三东万, bool 丄三三东且一万业丙, Object[] 万丈且不世业不丌丕) { }

	internal void 七七丌丕丙丗世一丐(byte 万上丆丐丐丆丏丐丙, byte 丑丙不丕丘丛丂七丛, 丐下丏丘三丙上三三 上世业且丁丝且丆丘, bool 丄三三东且一万业丙, Object[] 万丈且不世业不丌丕) { }

	private void 丌丛专丟丗东与丞丕(byte 丆丄丟丛丏丂丆丗万, object 丙万七丅与丄一丝丞, int 丅丕不且丙业丏丄丛) { }

	private void 且万丒丗世丒丏丗七() { }

}
