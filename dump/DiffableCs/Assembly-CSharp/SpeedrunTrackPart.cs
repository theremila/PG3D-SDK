//Type is in global namespace

public class SpeedrunTrackPart : MonoBehaviour
{
	internal enum 专丑丘丕万丒丟丐丗 : int
	{
		Easy = 0,
		Hard = 1,
		Reward = 2,
		Tutorial = 3,
	}

	public Transform endPoint; //Field offset: 0x20
	public Transform coinSpawnPoint; //Field offset: 0x28
	public int group; //Field offset: 0x30
	public 专丑丘丕万丒丟丐丗 type; //Field offset: 0x34
	[HideInInspector]
	public int poolIndex; //Field offset: 0x38

	public SpeedrunTrackPart() { }

	private void Awake() { }

	private void Update() { }

}
