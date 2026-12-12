//Type is in global namespace

public class TrainPathController : MonoBehaviour
{
	public TramPath startPath; //Field offset: 0x20
	[HideInInspector]
	public List<TramPath> allPath; //Field offset: 0x28
	[HideInInspector]
	public List<TramPath> checkpoints; //Field offset: 0x30
	private float 丌丘丁且上丐丈三丁; //Field offset: 0x38

	public TrainPathController() { }

	private void Awake() { }

	public 丏丏丒丘丙丞下万下 GetCheckpointsProgressFor(float 世丄万丂业丒丆丝专) { }

	public float GetDistanceProgressFor(float 丈丞上万丈丁东专丐) { }

	public TramPath GetPathByIndex(int 东三丑丗丟丟丑丘与) { }

	public void Reset() { }

	private void 万且丐丂丙业丅丈下(int 东三丑丗丟丟丑丘与) { }

}
