//Type is in global namespace

public class TramPath : MonoBehaviour
{
	public TramPath back; //Field offset: 0x20
	public TramPath next; //Field offset: 0x28
	[HideInInspector]
	public int myIndex; //Field offset: 0x30
	private Color 丗丕世不丞下世丌与; //Field offset: 0x34
	private Color 丏丈七丐丑丌丅专丝; //Field offset: 0x44
	private Color 东丅丄丅且丝世丅万; //Field offset: 0x54
	[HideInInspector]
	public float distance; //Field offset: 0x64
	[HideInInspector]
	public float distancePoint; //Field offset: 0x68
	public bool isCheckpoint; //Field offset: 0x6C
	public float checkpointAddTime; //Field offset: 0x70
	[HideInInspector]
	public bool wasReached; //Field offset: 0x74

	public TramPath() { }

	private void Awake() { }

}
