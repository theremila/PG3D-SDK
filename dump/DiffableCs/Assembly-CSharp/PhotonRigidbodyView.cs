//Type is in global namespace

[AddComponentMenu("Photon Networking/Photon Rigidbody View")]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PhotonView))]
public class PhotonRigidbodyView : MonoBehaviour, 业丅丌万下丞丁丅丅
{
	[SerializeField]
	private bool m_SynchronizeVelocity; //Field offset: 0x20
	[SerializeField]
	private bool m_SynchronizeAngularVelocity; //Field offset: 0x21
	private Rigidbody 下丁丕万不丈丁七且; //Field offset: 0x28

	public PhotonRigidbodyView() { }

	private void Awake() { }

	public override void OnPhotonSerializeView(丙丁丗丛丄丙丒七东 且丗专丅三丗丘一丗, 业且东丕三丁丟与世 丄丞专且世丞丗丘万) { }

}
