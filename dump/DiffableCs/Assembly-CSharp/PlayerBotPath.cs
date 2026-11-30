//Type is in global namespace

public class PlayerBotPath : MonoBehaviour
{
	[SerializeField]
	internal List<PlayerBotPathPoint> points; //Field offset: 0x20
	[SerializeField]
	internal PlayerBotPathWayPoint startWayPoint; //Field offset: 0x28
	[SerializeField]
	internal PlayerBotPathWayPoint finishWayPoint; //Field offset: 0x30

	public PlayerBotPath() { }

}
