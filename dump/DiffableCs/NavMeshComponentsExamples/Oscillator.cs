//Type is in global namespace

public class Oscillator : MonoBehaviour
{
	public float m_Amplitude; //Field offset: 0x20
	public float m_Period; //Field offset: 0x24
	public Vector3 m_Direction; //Field offset: 0x28
	private Vector3 m_StartPosition; //Field offset: 0x34

	public Oscillator() { }

	private void Start() { }

	private void Update() { }

}
