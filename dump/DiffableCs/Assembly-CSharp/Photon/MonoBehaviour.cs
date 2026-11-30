namespace Photon;

public class MonoBehaviour : MonoBehaviour
{
	private PhotonView pvCache; //Field offset: 0x20

	public PhotonView photonView
	{
		 get { } //Length: 124
	}

	public MonoBehaviour() { }

	public PhotonView get_photonView() { }

}
