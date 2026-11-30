namespace UnityStandardAssets.Utility;

public class TimedObjectDestructor : MonoBehaviour
{
	[SerializeField]
	private float m_TimeOut; //Field offset: 0x20
	[SerializeField]
	private bool m_DetachChildren; //Field offset: 0x24

	public TimedObjectDestructor() { }

	private void Awake() { }

	private void DestroyNow() { }

}
