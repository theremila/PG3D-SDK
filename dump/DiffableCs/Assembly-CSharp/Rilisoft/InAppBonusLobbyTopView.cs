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
	private InAppBonusLobbyButtonDependingObject 丛下专三丂丑丆万上; //Field offset: 0x48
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

	public virtual void UpdateView(bool 丛丝丄丄丅万一不与 = false) { }

	protected virtual void 世业丗丅丙丒与专丕() { }

}
