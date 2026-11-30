//Type is in global namespace

[RequireComponent(typeof(NavMeshAgent))]
public class ClickToMove : MonoBehaviour
{
	private NavMeshAgent m_Agent; //Field offset: 0x20
	private RaycastHit m_HitInfo; //Field offset: 0x28

	public ClickToMove() { }

	private void Start() { }

	private void Update() { }

}
