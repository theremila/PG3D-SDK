namespace UnityEngine.AI;

[AddComponentMenu("Navigation/NavMeshModifier", 32)]
[ExecuteInEditMode]
[HelpURL("https://github.com/Unity-Technologies/NavMeshComponents#documentation-draft")]
public class NavMeshModifier : MonoBehaviour
{
	private static readonly List<NavMeshModifier> s_NavMeshModifiers; //Field offset: 0x0
	[SerializeField]
	private bool m_OverrideArea; //Field offset: 0x20
	[SerializeField]
	private int m_Area; //Field offset: 0x24
	[SerializeField]
	private bool m_IgnoreFromBuild; //Field offset: 0x28
	[SerializeField]
	private List<Int32> m_AffectedAgents; //Field offset: 0x30

	public static List<NavMeshModifier> activeModifiers
	{
		 get { } //Length: 78
	}

	public int area
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool ignoreFromBuild
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool overrideArea
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static NavMeshModifier() { }

	public NavMeshModifier() { }

	public bool AffectsAgentType(int agentTypeID) { }

	public static List<NavMeshModifier> get_activeModifiers() { }

	public int get_area() { }

	public bool get_ignoreFromBuild() { }

	public bool get_overrideArea() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_area(int value) { }

	public void set_ignoreFromBuild(bool value) { }

	public void set_overrideArea(bool value) { }

}
