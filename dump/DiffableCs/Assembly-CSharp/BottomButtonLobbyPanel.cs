//Type is in global namespace

public class BottomButtonLobbyPanel : MonoBehaviour
{
	public GameObject leadersButton; //Field offset: 0x20
	public GameObject speedRunOfflineButton; //Field offset: 0x28
	public GameObject arenaOfflineButton; //Field offset: 0x30
	public GameObject friendsButton; //Field offset: 0x38
	public GameObject profileButton; //Field offset: 0x40
	public GameObject clansButtonContainer; //Field offset: 0x48
	public GameObject newsIndicator; //Field offset: 0x50
	public GameObject rewardMessageIndicator; //Field offset: 0x58
	[Header("Social panel settings")]
	public UIButton socialButton; //Field offset: 0x60
	public List<ButtonHandler> openCraftBtns; //Field offset: 0x68
	public List<GameObject> footersOnlineMode; //Field offset: 0x70
	public List<GameObject> footersOfflineMode; //Field offset: 0x78
	[Header("News")]
	public ButtonHandler openNewsBtn; //Field offset: 0x80

	public BottomButtonLobbyPanel() { }

}
