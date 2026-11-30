//Type is in global namespace

[RequireComponent(typeof(NavMeshAgent))]
public class RandomWalk : MonoBehaviour
{
	public float m_Range; //Field offset: 0x20
	private NavMeshAgent m_Agent; //Field offset: 0x28

	public RandomWalk() { }

	private void Start() { }

	private void Update() { }

}
