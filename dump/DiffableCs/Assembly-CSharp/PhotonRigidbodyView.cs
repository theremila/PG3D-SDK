//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon Rigidbody View")]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PhotonView))]
public class PhotonRigidbodyView : MonoBehaviour, 业丞专与丗丁不丏上
{
	[SerializeField]
	private bool m_SynchronizeVelocity; //Field offset: 0x20
	[SerializeField]
	private bool m_SynchronizeAngularVelocity; //Field offset: 0x21
	private Rigidbody 丂丐三丈与丛丛且专; //Field offset: 0x28

	public PhotonRigidbodyView() { }

	private void Awake() { }

	public override void OnPhotonSerializeView(万万丐专世丟七丝丏 丁万丟丐与丌丒丒丅, 丙专三丏丌丒业一且 世丐丗丙丙丒丒丏丄) { }

}
