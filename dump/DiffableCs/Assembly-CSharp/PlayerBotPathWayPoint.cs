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
	private List<Vector3[]> 万丒丙七丅丐且一丂; //Field offset: 0x40
	internal Transform 丌丙下丆业丒且一丄; //Field offset: 0x48
	internal Color 丆丞丏丟丌与下丕丑; //Field offset: 0x50
	private Color 丞丗万丄丌东下丗丐; //Field offset: 0x60
	private Color 丁丘丂东世东丅万丈; //Field offset: 0x70

	public PlayerBotPathWayPoint() { }

	private void Awake() { }

	public Vector3 randomPoint(float 三不丐丗丟业丑丄丌) { }

}
