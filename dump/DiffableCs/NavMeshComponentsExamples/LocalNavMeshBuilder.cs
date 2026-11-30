//Type is in global namespace

[DefaultExecutionOrder(-102)]
public class LocalNavMeshBuilder : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Start>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LocalNavMeshBuilder <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <Start>d__6(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public Transform m_Tracked; //Field offset: 0x20
	public Vector3 m_Size; //Field offset: 0x28
	private NavMeshData m_NavMesh; //Field offset: 0x38
	private AsyncOperation m_Operation; //Field offset: 0x40
	private NavMeshDataInstance m_Instance; //Field offset: 0x48
	private List<NavMeshBuildSource> m_Sources; //Field offset: 0x50

	public LocalNavMeshBuilder() { }

	private void OnDisable() { }

	private void OnDrawGizmosSelected() { }

	private void OnEnable() { }

	private static Vector3 Quantize(Vector3 v, Vector3 quant) { }

	private Bounds QuantizedBounds() { }

	[IteratorStateMachine(typeof(<Start>d__6))]
	private IEnumerator Start() { }

	private void UpdateNavMesh(bool asyncUpdate = false) { }

}
