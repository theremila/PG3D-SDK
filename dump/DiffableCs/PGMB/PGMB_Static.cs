//Type is in global namespace

[DisallowMultipleComponent]
public class PGMB_Static : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, Boolean> <>9__4_1; //Field offset: 0x8
		public static Func<GameObject, Boolean> <>9__4_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <MakeStatic>b__4_0(GameObject o) { }

		internal bool <MakeStatic>b__4_1(GameObject o) { }

	}

	public Vector3 minBounds; //Field offset: 0x20
	public Vector3 maxBounds; //Field offset: 0x2C
	public float gridSize; //Field offset: 0x38

	public PGMB_Static() { }

	private void DrawBoxGizmo(Vector3 min, Vector3 max, Color color) { }

	private List<GameObject> FindObjectsToStaticInRoot() { }

	public void MakeStatic() { }

	private void OnDisable() { }

	private void OnDrawGizmosSelected() { }

	private void Start() { }

}
