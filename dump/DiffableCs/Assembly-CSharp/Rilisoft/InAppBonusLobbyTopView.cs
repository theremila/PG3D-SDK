namespace Rilisoft;

internal class InAppBonusLobbyTopView : InAppBonusLobbyViewBase
{
	[Header("Common")]
	[SerializeField]
	private GameObject _badge; //Field offset: 0x30
	[SerializeField]
	private GameObject _eventSpinAvailableOfferWall; //Field offset: 0x38
	[SerializeField]
	private GameObject actionDependingObjectsHolder; //Field offset: 0x40
	private InAppBonusLobbyButtonDependingObject 专上丛不专丁世丈丆; //Field offset: 0x48
	[SerializeField]
	private MultButton multButton; //Field offset: 0x50
	[SerializeField]
	private InAppBonusLobbyButtonDependingObject _offerwallObj; //Field offset: 0x58
	[Header("[ base ]")]
	[SerializeField]
	private UILabel _timeLeftLabel; //Field offset: 0x60
	[SerializeField]
	private InAppBonusLobbyButtonDependingObject _vipObj; //Field offset: 0x68

	public InAppBonusLobbyTopView() { }

	public virtual void Interact() { }

	private void OnClick() { }

	public virtual void UpdateView(bool 丈丌丞丂上不丌丐下 = false) { }

	protected virtual void 丁业专丗丐且丌丆丙() { }

}
