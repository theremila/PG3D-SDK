//Type is in global namespace

public class CampaignLevelCompleteRewardSettings : MonoBehaviour
{
	public UIGrid grid; //Field offset: 0x20
	public GameObject coinsMultiplierContainer; //Field offset: 0x28
	public GameObject gemsMultyplierContainer; //Field offset: 0x30
	public GameObject expMultiplier; //Field offset: 0x38
	public GameObject normalBackground; //Field offset: 0x40
	public GameObject premiumBackground; //Field offset: 0x48
	public List<UILabel> boxCompletedLabels; //Field offset: 0x50
	public List<UILabel> bossDefeatedHeader; //Field offset: 0x58
	public List<UILabel> missionHeader; //Field offset: 0x60
	public List<UILabel> coinsMultiplierLabels; //Field offset: 0x68
	public List<UILabel> gemsMultiplierLabels; //Field offset: 0x70
	public List<UILabel> expMultiplierLabels; //Field offset: 0x78
	public List<UILabel> coinsRewardLabels; //Field offset: 0x80
	public List<UILabel> gemsRewrdLabels; //Field offset: 0x88
	public List<UILabel> experienceRewardLabels; //Field offset: 0x90
	public Transform coinsReward; //Field offset: 0x98
	public Transform badcode; //Field offset: 0xA0
	public Transform cubeHead; //Field offset: 0xA8
	public Transform experienceReward; //Field offset: 0xB0
	public Transform gemsReward; //Field offset: 0xB8

	public CampaignLevelCompleteRewardSettings() { }

}
