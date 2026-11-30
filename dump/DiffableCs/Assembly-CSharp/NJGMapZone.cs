//Type is in global namespace

[AddComponentMenu("NJG MiniMap/Map Zone")]
[ExecuteInEditMode]
[RequireComponent(typeof(SphereCollider))]
public class NJGMapZone : MonoBehaviour
{
	public static List<NJGMapZone> list; //Field offset: 0x0
	public string triggerTag; //Field offset: 0x20
	public string zone; //Field offset: 0x28
	public string level; //Field offset: 0x30
	public int colliderRadius; //Field offset: 0x38
	public bool generateOnTrigger; //Field offset: 0x3C
	[SerializeField]
	private SphereCollider mCollider; //Field offset: 0x40
	private NJGMapBase 东丂三丑不东一丛丙; //Field offset: 0x48

	public Color 下三东上丆三丘丟丈
	{
		 get { } //Length: 167
	}

	public SphereCollider 东丑丞丁东万丒不丏
	{
		 get { } //Length: 243
	}

	private static NJGMapZone() { }

	public NJGMapZone() { }

	private void Awake() { }

	public Color get_color() { }

	public SphereCollider get_zoneCollider() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnTriggerEnter(Collider 一东上上丐与丘丐东) { }

}
