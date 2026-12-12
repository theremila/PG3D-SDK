//Type is in global namespace

public class TerrainObjectsPull : MonoBehaviour
{
	internal class Chunk
	{
		public List<String> objectsInChunk; //Field offset: 0x10
		public MyDictionaryOfVector3 positions; //Field offset: 0x18
		public MyDictionaryOfQuaternion rotations; //Field offset: 0x20
		public MyDictionaryOfVector3 scales; //Field offset: 0x28
		public Rect rect; //Field offset: 0x30
		public Vector2 id; //Field offset: 0x40

		public Chunk() { }

	}

	internal class MyDictionaryOfInts : SerializableDictionary<String, Int32>
	{

		public MyDictionaryOfInts() { }

	}

	internal class MyDictionaryOfPoolObjects : SerializableDictionary<String, PoolObjListHolder>
	{

		public MyDictionaryOfPoolObjects() { }

	}

	internal class MyDictionaryOfQuaternion : SerializableDictionary<String, QuaternionListHolder>
	{

		public MyDictionaryOfQuaternion() { }

	}

	internal class MyDictionaryOfVector3 : SerializableDictionary<String, Vector3ListHolder>
	{

		public MyDictionaryOfVector3() { }

	}

	internal class PoolObj
	{
		public Transform obj; //Field offset: 0x10
		private bool _inUse; //Field offset: 0x18
		public int currentChunk; //Field offset: 0x1C
		[HideInInspector]
		[SerializeField]
		private Collider[] _coliders; //Field offset: 0x20
		[HideInInspector]
		[SerializeField]
		private Renderer[] _renderers; //Field offset: 0x28
		[HideInInspector]
		[SerializeField]
		private LODGroup _lodGroup; //Field offset: 0x30
		private bool _needTurnOnColliders; //Field offset: 0x38
		private int _collidersRecalculationFrame; //Field offset: 0x3C

		public bool inUse
		{
			 get { } //Length: 5
			 set { } //Length: 17
		}

		private bool NeedTurnOnColliders
		{
			private get { } //Length: 364
		}

		public PoolObj() { }

		public bool get_inUse() { }

		private bool get_NeedTurnOnColliders() { }

		public void set_inUse(bool 丞丟丙丅下万丒丙七) { }

		public void 一丄丈且丐东不丅专(bool 一丕丝且丌业丕不业) { }

		public void 丈不万丟东专丟业丒(Transform 业丈与丕下七丑丕丏) { }

		public void 丈不万丟东专丟业丒(Transform 业丈与丕下七丑丕丏, bool 一东丂丒一下丁丘业) { }

		public void 不丌丗三丌丘丐三专() { }

	}

	internal class PoolObjListHolder
	{
		public List<PoolObj> entityList; //Field offset: 0x10

		public PoolObjListHolder() { }

	}

	internal class QuaternionListHolder
	{
		public List<Quaternion> entityList; //Field offset: 0x10

		public QuaternionListHolder() { }

	}

	internal class Vector3ListHolder
	{
		public List<Vector3> entityList; //Field offset: 0x10

		public Vector3ListHolder() { }

	}

	[CompilerGenerated]
	private sealed class 丑丑不丄世丈七上丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TerrainObjectsPull <>4__this; //Field offset: 0x20
		public float framesDelay; //Field offset: 0x28
		public int chunkID; //Field offset: 0x2C
		private int <i>5__2; //Field offset: 0x30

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
		public 丑丑不丄世丈七上丒(int <>1__state) { }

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

	public int minInstances; //Field offset: 0x20
	public Vector3 terrainMinBounds; //Field offset: 0x24
	public Vector3 terrainMaxBounds; //Field offset: 0x30
	public bool CheckOnly; //Field offset: 0x3C
	public MyDictionaryOfPoolObjects pool; //Field offset: 0x40
	public MyDictionaryOfInts poolUseCounter; //Field offset: 0x48
	private List<Int32> 丟七专丁丏丒丆丈丏; //Field offset: 0x50
	private List<Int32> 丟丆丗丒丝丟业丈丝; //Field offset: 0x58
	private List<String> 丘且丘丕丕丐下东业; //Field offset: 0x60
	private List<PoolObj> 东业丈丏专丞丑丗丞; //Field offset: 0x68
	private WaitForEndOfFrame 七丐丘上丝不丂丗下; //Field offset: 0x70
	public int Grid; //Field offset: 0x78
	public float size; //Field offset: 0x7C
	public Chunk[] chunks; //Field offset: 0x80
	public List<String> Names; //Field offset: 0x88

	public TerrainObjectsPull() { }

	private void OnDrawGizmosSelected() { }

	public void PlaceObjects(int 丛丟丆丅丆丞丟丗丁, int 世下业丈东丟万丝丂) { }

	private void 丂世丑丞丘丐上丑不() { }

	private void 七七丝东丐万专丅丛(int 且丛世与丑丄丂与丛) { }

	private int 丅丞上丌东世丟丕专(int 丛丟丆丅丆丞丟丗丁, int 世下业丈东丟万丝丂, int 丘丒业丂丙丆丒丂丝) { }

	private int 丆丕丟且且丒丈专丑(Vector3 丌丅与丙丈三丟不三) { }

	private void 三丈下丈万丁丁丟丄(List<PoolObj> 东丞丛且丈丈丆丅七, int 丗丟世下不不丂丄丁) { }

	private int 三丘丂丄丙业丝丆业(int 丛丟丆丅丆丞丟丗丁, int 世下业丈东丟万丝丂, string 丄不丛万东业丗丕一) { }

	private void 不丌丗三丌丘丐三专() { }

	private int 与丘丞丈世丛且世下(Vector2 下丑丒丅丌丕上七丝) { }

	private int 丑丅上上丅丌丑丄一(int 丛丟丆丅丆丞丟丗丁, int 世下业丈东丟万丝丂, string 丄不丛万东业丗丕一) { }

	private float 丑丘不一东丄万三专(float 丛丟丆丅丆丞丟丗丁, float 丑丞丞丂世一上且丁, float 专一丘丐丈一丈与丄, float 丘丄丞一且丏丅不丙, float 专丑万上东专丙丞三) { }

	[IteratorStateMachine(typeof(丑丑不丄世丈七上丒))]
	private IEnumerator 丕专丞丑丆业丙七丆(int 且丛世与丑丄丂与丛, float 丂专专东一世丄丈七) { }

	private void 东上丙丙下三与上丒() { }

	private void 丝丛万丄丙世丝万丂(int 且丛世与丑丄丂与丛) { }

}
