namespace Unity.AI.Navigation;

[AddComponentMenu("Navigation/NavMesh Link", 33)]
[DefaultExecutionOrder(-101)]
[ExecuteAlways]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshLink.html")]
public class NavMeshLink : MonoBehaviour
{
	private static readonly List<NavMeshLink> s_Tracked; //Field offset: 0x0
	[HideInInspector]
	[SerializeField]
	private byte m_SerializedVersion; //Field offset: 0x20
	[SerializeField]
	private int m_AgentTypeID; //Field offset: 0x24
	[SerializeField]
	private Vector3 m_StartPoint; //Field offset: 0x28
	[SerializeField]
	private Vector3 m_EndPoint; //Field offset: 0x34
	[SerializeField]
	private Transform m_StartTransform; //Field offset: 0x40
	[SerializeField]
	private Transform m_EndTransform; //Field offset: 0x48
	[SerializeField]
	private bool m_Activated; //Field offset: 0x50
	[SerializeField]
	private float m_Width; //Field offset: 0x54
	[Min(0)]
	[SerializeField]
	private float m_CostModifier; //Field offset: 0x58
	[SerializeField]
	private bool m_IsOverridingCost; //Field offset: 0x5C
	[SerializeField]
	private bool m_Bidirectional; //Field offset: 0x5D
	[SerializeField]
	private bool m_AutoUpdatePosition; //Field offset: 0x5E
	[SerializeField]
	private int m_Area; //Field offset: 0x60
	private NavMeshLinkInstance m_LinkInstance; //Field offset: 0x64
	private bool m_StartTransformWasEmpty; //Field offset: 0x68
	private bool m_EndTransformWasEmpty; //Field offset: 0x69
	private Vector3 m_LastStartWorldPosition; //Field offset: 0x6C
	private Vector3 m_LastEndWorldPosition; //Field offset: 0x78
	private Vector3 m_LastPosition; //Field offset: 0x84
	private Quaternion m_LastRotation; //Field offset: 0x90

	public bool activated
	{
		 get { } //Length: 5
		 set { } //Length: 14
	}

	public int agentTypeID
	{
		 get { } //Length: 4
		 set { } //Length: 59
	}

	public int area
	{
		 get { } //Length: 4
		 set { } //Length: 59
	}

	public bool autoUpdate
	{
		 get { } //Length: 5
		 set { } //Length: 135
	}

	[Obsolete("autoUpdatePositions has been deprecated. Use autoUpdate instead. (UnityUpgradable) -> autoUpdate")]
	public bool autoUpdatePositions
	{
		 get { } //Length: 5
		 set { } //Length: 135
	}

	public bool bidirectional
	{
		 get { } //Length: 5
		 set { } //Length: 59
	}

	[Obsolete("biDirectional has been deprecated. Use bidirectional instead. (UnityUpgradable) -> bidirectional")]
	public bool biDirectional
	{
		 get { } //Length: 5
		 set { } //Length: 59
	}

	public float costModifier
	{
		 get { } //Length: 19
		 set { } //Length: 137
	}

	[Obsolete("costOverride has been deprecated. Use costModifier instead. (UnityUpgradable) -> costModifier")]
	public float costOverride
	{
		 get { } //Length: 19
		 set { } //Length: 137
	}

	public Vector3 endPoint
	{
		 get { } //Length: 19
		 set { } //Length: 138
	}

	public Transform endTransform
	{
		 get { } //Length: 5
		 set { } //Length: 158
	}

	public bool occupied
	{
		 get { } //Length: 10
	}

	public Vector3 startPoint
	{
		 get { } //Length: 19
		 set { } //Length: 138
	}

	public Transform startTransform
	{
		 get { } //Length: 5
		 set { } //Length: 158
	}

	public float width
	{
		 get { } //Length: 6
		 set { } //Length: 87
	}

	private static NavMeshLink() { }

	public NavMeshLink() { }

	private void AddLink() { }

	private static void AddTracking(NavMeshLink link) { }

	private void Awake() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void ClearTrackedList() { }

	public bool get_activated() { }

	public int get_agentTypeID() { }

	public int get_area() { }

	public bool get_autoUpdate() { }

	public bool get_autoUpdatePositions() { }

	public bool get_bidirectional() { }

	public bool get_biDirectional() { }

	public float get_costModifier() { }

	public float get_costOverride() { }

	public Vector3 get_endPoint() { }

	public Transform get_endTransform() { }

	public bool get_occupied() { }

	public Vector3 get_startPoint() { }

	public Transform get_startTransform() { }

	public float get_width() { }

	internal void GetLocalPositions(out Vector3 localStartPosition, out Vector3 localEndPosition) { }

	internal void GetWorldPositions(out Vector3 worldStartPosition, out Vector3 worldEndPosition) { }

	internal bool HaveTransformsChanged() { }

	internal Matrix4x4 LocalToWorldUnscaled() { }

	private void OnDidApplyAnimationProperties() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal void RecordEndpointTransforms() { }

	private static void RemoveTracking(NavMeshLink link) { }

	public void set_activated(bool value) { }

	public void set_agentTypeID(int value) { }

	public void set_area(int value) { }

	public void set_autoUpdate(bool value) { }

	public void set_autoUpdatePositions(bool value) { }

	public void set_bidirectional(bool value) { }

	public void set_biDirectional(bool value) { }

	public void set_costModifier(float value) { }

	public void set_costOverride(float value) { }

	public void set_endPoint(Vector3 value) { }

	public void set_endTransform(Transform value) { }

	public void set_startPoint(Vector3 value) { }

	public void set_startTransform(Transform value) { }

	public void set_width(float value) { }

	public void UpdateLink() { }

	[Obsolete("UpdatePositions() has been deprecated. Use UpdateLink() instead. (UnityUpgradable) -> UpdateLink(*)")]
	public void UpdatePositions() { }

	private static void UpdateTrackedInstances() { }

	private void UpgradeSerializedVersion() { }

}
