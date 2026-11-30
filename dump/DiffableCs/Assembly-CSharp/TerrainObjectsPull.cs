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

		public void set_inUse(bool 丞丟丟上七丗不下丐) { }

		public void 万万丟丂丞业且世丑() { }

		public void 万丘丌丟不丛丛丑丂(bool 下丛万丄丈一丗丘丕) { }

		public void 不丆与丅丟丑七下丝(Transform 万丑丂丂丛万丐丌丂) { }

		public void 不丆与丅丟丑七下丝(Transform 万丑丂丂丛万丐丌丂, bool 丟丄下丅与下三丈丏) { }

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
	private sealed class 丙不与不下丙丒且与 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丙不与不下丙丒且与(int <>1__state) { }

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
	private List<Int32> 不丑丌丏一丁丆一东; //Field offset: 0x50
	private List<Int32> 下丁与且丟三东丄丑; //Field offset: 0x58
	private List<String> 丝丗下丕三世丐丌下; //Field offset: 0x60
	private List<PoolObj> 下丄下丘丕丈丌一下; //Field offset: 0x68
	private WaitForEndOfFrame 丐下丗与专丛三一丆; //Field offset: 0x70
	public int Grid; //Field offset: 0x78
	public float size; //Field offset: 0x7C
	public Chunk[] chunks; //Field offset: 0x80
	public List<String> Names; //Field offset: 0x88

	public TerrainObjectsPull() { }

	private void OnDrawGizmosSelected() { }

	public void PlaceObjects(int 丈丞丗丞丞丂世丆丒, int 丅三丟丌不丙丙丆世) { }

	private void 万丄丄丅丕丛丆世丝(int 业一专丙专万世丂丏) { }

	private void 万万丟丂丞业且世丑() { }

	private int 丈七丛东丏丝丝丙丄(int 丈丞丗丞丞丂世丆丒, int 丅三丟丌不丙丙丆世, string 丐万专专世上丘丁丏) { }

	private int 丈不丈丙丂七丐下丛(int 丈丞丗丞丞丂世丆丒, int 丅三丟丌不丙丙丆世, int 三丝丏万丒丆丙丟丙) { }

	private void 下丁且丈丝丄丐丞丝() { }

	private int 丌世丝丑丂丛丞丌丐(Vector3 丝不丗丙丏丌万丌丂) { }

	private void 与丘七丈丐一丕不万(int 业一专丙专万世丂丏) { }

	private int 与丛丈上下业丈丐丒(Vector2 丈丄丅上丄丘三东业) { }

	private int 丐东七丒丞与东丞专(int 丈丞丗丞丞丂世丆丒, int 丅三丟丌不丙丙丆世, string 丐万专专世上丘丁丏) { }

	private void 丒与丕丁丛不丞世丝() { }

	[IteratorStateMachine(typeof(丙不与不下丙丒且与))]
	private IEnumerator 丘七丗世丕丞丐丈世(int 业一专丙专万世丂丏, float 丒专七丗三上万丝一) { }

	private void 业一三丄丂丆丂世丏(List<PoolObj> 三业丛丝丄下丐丘丗, int 且丌丑丟丟一世不丙) { }

	private float 业丌与丗且丙丙丌且(float 丈丞丗丞丞丂世丆丒, float 丌丄东且丅丟且丟丏, float 下东三三丝丌丂且七, float 下业丄丟丒丛丙丆丕, float 丘丑丆丛丞丈丏上丕) { }

}
