//Type is in global namespace

public class TeamDuelPlayerIcons : MonoBehaviour
{
	public TeamDuelPlayerIcon[] teamDuelRedPlayerIcons; //Field offset: 0x20
	public TeamDuelPlayerIcon[] teamDuelBluePlayerIcons; //Field offset: 0x28
	public GameObject winningBlue; //Field offset: 0x30
	public GameObject winningRed; //Field offset: 0x38
	public GameObject mineBlue; //Field offset: 0x40

	public TeamDuelPlayerIcons() { }

	private void Awake() { }

	private void Update() { }

}
