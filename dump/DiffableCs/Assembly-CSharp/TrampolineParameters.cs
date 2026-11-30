//Type is in global namespace

public class TrampolineParameters : MonoBehaviour
{
	public float force; //Field offset: 0x20
	[Range(1, 5)]
	public float decaySpeed; //Field offset: 0x24

	public TrampolineParameters() { }

}
