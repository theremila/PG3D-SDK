namespace PGCompany.FreePlay.Squad;

public class PlayerUi : PGBehaviour
{
	[SerializeField]
	private UILabel _nick; //Field offset: 0x50
	[SerializeField]
	private GameObject _myPlayerContainer; //Field offset: 0x58
	[SerializeField]
	private GameObject _inMySquadContainer; //Field offset: 0x60
	[SerializeField]
	private GameObject _inOtherSquadContainer; //Field offset: 0x68
	[SerializeField]
	private GameObject _inviteSentAndNoResponseContainer; //Field offset: 0x70
	[SerializeField]
	private GameObject _canInviteContainer; //Field offset: 0x78
	[SerializeField]
	private GameObject _tooFarContainer; //Field offset: 0x80
	private string 与不丘丛与丟且丏三; //Field offset: 0x88
	public Action<String> InviteClicked; //Field offset: 0x90

	public PlayerUi() { }

	public void DisableAllStates() { }

	public void SetCanInvite() { }

	public void SetData(string 丞丘下三丗且七丄丏) { }

	public void SetInMySquad() { }

	public void SetInOtherSquad() { }

	public void SetInviteSent() { }

	public void SetMyPlayer() { }

	public void SetName(string 丑丏丝丛丌东丄丛丁) { }

	public void SetTooFar() { }

	public void U_InviteClicked() { }

}
