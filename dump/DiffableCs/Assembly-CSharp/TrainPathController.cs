//Type is in global namespace

public class TrainPathController : MonoBehaviour
{
	public TramPath startPath; //Field offset: 0x20
	[HideInInspector]
	public List<TramPath> allPath; //Field offset: 0x28
	[HideInInspector]
	public List<TramPath> checkpoints; //Field offset: 0x30
	private float 丏丕丕万且丕一丟丛; //Field offset: 0x38

	public TrainPathController() { }

	private void Awake() { }

	public 万丗丐业丝丞丕且且 GetCheckpointsProgressFor(float 业丟丛一与七东丈丆) { }

	public float GetDistanceProgressFor(float 丈丟丌丞丕丛东丛丄) { }

	public TramPath GetPathByIndex(int 丏丛七专三丕丆世一) { }

	public void Reset() { }

	private void 丌业万丁丅不丑业世(int 丏丛七专三丕丆世一) { }

}
