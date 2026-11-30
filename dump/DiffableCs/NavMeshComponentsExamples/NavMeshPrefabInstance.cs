//Type is in global namespace

[DefaultExecutionOrder(-102)]
[ExecuteInEditMode]
public class NavMeshPrefabInstance : MonoBehaviour
{
	private static readonly List<NavMeshPrefabInstance> s_TrackedInstances; //Field offset: 0x0
	[SerializeField]
	private NavMeshData m_NavMesh; //Field offset: 0x20
	[SerializeField]
	private bool m_FollowTransform; //Field offset: 0x28
	private NavMeshDataInstance m_Instance; //Field offset: 0x2C
	private Vector3 m_Position; //Field offset: 0x30
	private Quaternion m_Rotation; //Field offset: 0x3C

	public bool followTransform
	{
		 get { } //Length: 5
		 set { } //Length: 27
	}

	public NavMeshData navMeshData
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public static List<NavMeshPrefabInstance> trackedInstances
	{
		 get { } //Length: 78
	}

	private static NavMeshPrefabInstance() { }

	public NavMeshPrefabInstance() { }

	private void AddInstance() { }

	private void AddTracking() { }

	public bool get_followTransform() { }

	public NavMeshData get_navMeshData() { }

	public static List<NavMeshPrefabInstance> get_trackedInstances() { }

	private bool HasMoved() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void RemoveTracking() { }

	public void set_followTransform(bool value) { }

	public void set_navMeshData(NavMeshData value) { }

	private void SetFollowTransform(bool value) { }

	public void UpdateInstance() { }

	private static void UpdateTrackedInstances() { }

}
