//Type is in global namespace

internal sealed class MatchHistoryBlockerProfile : PGBehaviour
{
	[SerializeField]
	private GameObject[] _enableIfBlocked; //Field offset: 0x50
	[SerializeField]
	private GameObject[] _disableIfBlocked; //Field offset: 0x58
	[SerializeField]
	private UILabel _matchHistoryLockerLabel; //Field offset: 0x60
	[SerializeField]
	private UILabel _unlockLabel; //Field offset: 0x68

	public MatchHistoryBlockerProfile() { }

	private void OnEnable() { }

}
