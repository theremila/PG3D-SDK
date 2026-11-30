//Type is in global namespace

[DefaultExecutionOrder(-200)]
public class RandomInstancing : MonoBehaviour
{
	public GameObject m_Prefab; //Field offset: 0x20
	public int m_PoolSize; //Field offset: 0x28
	public int m_InstancesPerTile; //Field offset: 0x2C
	public bool m_RandomPosition; //Field offset: 0x30
	public bool m_RandomOrientation; //Field offset: 0x31
	public float m_Height; //Field offset: 0x34
	public int m_BaseHash; //Field offset: 0x38
	public float m_Size; //Field offset: 0x3C
	private List<Transform> m_Instances; //Field offset: 0x40
	private int m_Used; //Field offset: 0x48
	private int m_LocX; //Field offset: 0x4C
	private int m_LocZ; //Field offset: 0x50

	public RandomInstancing() { }

	private void Awake() { }

	private static int Hash2(int i, int j) { }

	private void OnDestroy() { }

	private void OnEnable() { }

	private static float Random(ref int seed) { }

	private void Update() { }

	private void UpdateInstances() { }

	private int UpdateTileInstances(int i, int j) { }

}
