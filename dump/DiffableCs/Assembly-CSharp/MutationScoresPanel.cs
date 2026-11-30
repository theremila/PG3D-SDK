//Type is in global namespace

internal sealed class MutationScoresPanel : PGBehaviour
{
	[SerializeField]
	private GameObject friendsHumanIcon; //Field offset: 0x50
	[SerializeField]
	private GameObject enemiesHumanIcon; //Field offset: 0x58
	[SerializeField]
	private GameObject friendsZombieIcon; //Field offset: 0x60
	[SerializeField]
	private GameObject enemiesZombieIcon; //Field offset: 0x68
	[SerializeField]
	private UILabel friendsActiveLabel; //Field offset: 0x70
	[SerializeField]
	private UILabel enemiesActiveLabel; //Field offset: 0x78

	public MutationScoresPanel() { }

	private void Update() { }

}
