//Type is in global namespace

public class NetworkStartTableCupAnimationEventsHandler : MonoBehaviour
{
	[SerializeField]
	private NetworkStartTableNGUIController networkStartTableNGUIController; //Field offset: 0x20
	[SerializeField]
	private AudioClip placeUpSound; //Field offset: 0x28
	[SerializeField]
	private AudioClip placeDownSound; //Field offset: 0x30

	public NetworkStartTableCupAnimationEventsHandler() { }

	public void OnCanChangeTournamentPlcaeOnCup() { }

	public void OnPlaceDownSpin() { }

	public void OnPlaceUpSpin() { }

}
