namespace Rilisoft;

internal class LeprechauntLobbyHeader : MonoBehaviour
{
	public GameObject CoinsIcon; //Field offset: 0x20
	public TextMeshBounds DaysLeft; //Field offset: 0x28
	public GameObject GemsIcon; //Field offset: 0x30
	public TextMeshBounds GemsRewardAvailable; //Field offset: 0x38
	public GameObject GemsRewardAvailableGO; //Field offset: 0x40
	public TextMeshBounds RewardTimeLeft; //Field offset: 0x48

	public LeprechauntLobbyHeader() { }

}
