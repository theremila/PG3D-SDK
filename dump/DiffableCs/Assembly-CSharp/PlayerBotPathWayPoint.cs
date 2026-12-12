//Type is in global namespace

[ExecuteInEditMode]
public class PlayerBotPathWayPoint : MonoBehaviour
{
	[SerializeField]
	internal float radius; //Field offset: 0x20
	[Range(0, 50)]
	[SerializeField]
	internal int weight; //Field offset: 0x24
	[SerializeField]
	internal bool isDefence; //Field offset: 0x28
	[Obsolete("This is deprecated!")]
	[SerializeField]
	internal List<PlayerBotPath> startedPaths; //Field offset: 0x30
	[SerializeField]
	internal List<PlayerBotPathWayPoint> reachableWayPoints; //Field offset: 0x38
	private List<Vector3[]> 丄万三专丞七一与东; //Field offset: 0x40
	internal Transform 上专七万丂丅丑七丙; //Field offset: 0x48
	internal Color 丘丕丘七丅东与不丐; //Field offset: 0x50
	private Color 与丛丏丑丘丅丒业丆; //Field offset: 0x60
	private Color 万丅丁丝丘业三世丑; //Field offset: 0x70

	public PlayerBotPathWayPoint() { }

	private void Awake() { }

	public Vector3 randomPoint(float 一丅与下丂世丞与丘) { }

}
