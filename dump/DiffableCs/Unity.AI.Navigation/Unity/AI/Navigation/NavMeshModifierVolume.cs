namespace Unity.AI.Navigation;

[AddComponentMenu("Navigation/NavMesh Modifier Volume", 31)]
[ExecuteAlways]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshModifierVolume.html")]
public class NavMeshModifierVolume : MonoBehaviour
{
	private static readonly List<NavMeshModifierVolume> s_NavMeshModifiers; //Field offset: 0x0
	[HideInInspector]
	[SerializeField]
	private byte m_SerializedVersion; //Field offset: 0x20
	[SerializeField]
	private Vector3 m_Size; //Field offset: 0x24
	[SerializeField]
	private Vector3 m_Center; //Field offset: 0x30
	[SerializeField]
	private int m_Area; //Field offset: 0x3C
	[SerializeField]
	private List<Int32> m_AffectedAgents; //Field offset: 0x40

	public static List<NavMeshModifierVolume> activeModifiers
	{
		 get { } //Length: 78
	}

	public int area
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public Vector3 center
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Vector3 size
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	private static NavMeshModifierVolume() { }

	public NavMeshModifierVolume() { }

	public bool AffectsAgentType(int agentTypeID) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void ClearNavMeshModifiers() { }

	public static List<NavMeshModifierVolume> get_activeModifiers() { }

	public int get_area() { }

	public Vector3 get_center() { }

	public Vector3 get_size() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_area(int value) { }

	public void set_center(Vector3 value) { }

	public void set_size(Vector3 value) { }

}
