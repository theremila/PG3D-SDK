//Type is in global namespace

public class TrainingCompletedRewardWindowSettings : MonoBehaviour
{
	public List<UILabel> armorNameLabels; //Field offset: 0x20
	public List<UILabel> exp; //Field offset: 0x28
	public List<UILabel> gems; //Field offset: 0x30
	public List<UILabel> coins; //Field offset: 0x38

	public TrainingCompletedRewardWindowSettings() { }

	private void Awake() { }

}
