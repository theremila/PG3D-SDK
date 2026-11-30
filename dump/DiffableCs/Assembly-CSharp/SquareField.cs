//Type is in global namespace

internal class SquareField : MonoBehaviour
{
	internal const float 东专丁丟丅丏万丗一; //Field offset: 0x0
	internal static SquareField 下万丝丛业丁一丕丁; //Field offset: 0x0
	[SerializeField]
	internal float minDistanceDelta; //Field offset: 0x20
	[SerializeField]
	internal float distanceDelta; //Field offset: 0x24
	internal Dictionary<GameObject, FortBuildingPlace> 丘丙丝与丘丟万专丄; //Field offset: 0x28
	[CompilerGenerated]
	private Action<GameObject> 丌丕丗东丛丅丒丌与; //Field offset: 0x30
	private GameObject 丕丌三东三丌万七丙; //Field offset: 0x38
	[SerializeField]
	private float _cellSize; //Field offset: 0x40
	[SerializeField]
	private Transform _objectsPlacePoint; //Field offset: 0x48
	[SerializeField]
	private Transform _tankGameObject; //Field offset: 0x50
	[SerializeField]
	private FortFieldObjectUI _selectedObjectUi; //Field offset: 0x58
	internal Vector3 三丏业万丙万丄丌丆; //Field offset: 0x60
	internal SquareFieldCell 丏丈下丌一丒丄丗丄; //Field offset: 0x70
	[SerializeField]
	private float lerpSpeed; //Field offset: 0x78
	[SerializeField]
	private float lerpHeightSpeed; //Field offset: 0x7C
	[SerializeField]
	private float delta; //Field offset: 0x80
	internal bool 丕丈丒三业丆丑下丟; //Field offset: 0x84
	private readonly Dictionary<SquareFieldCellSize, GameObject> 三世丈丞且丛丗且丆; //Field offset: 0x88

	internal event Action<GameObject> 丌丕丗东丛丅丒丌与
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public GameObject 丄万三与不丏丕丄专
	{
		 get { } //Length: 5
		 set { } //Length: 61
	}

	internal PlaceableItemSettings 丒不三上丒丛且一不
	{
		internal get { } //Length: 198
	}

	public SquareField() { }

	private void Awake() { }

	public GameObject get_SelectedObject() { }

	private void OnEnable() { }

	public void set_SelectedObject(GameObject 丞丟丟上七丗不下丐) { }

	private void Update() { }

	internal FortBuildingPlace 七万丟万丐丄一丝与(GameObject 丅丞下三丝丕万丙三) { }

	internal static Vector3 七丙与丈不丌上世丛(Vector3 丝不丗丙丏丌万丌丂, float 丐丟七丘七丅且七丙) { }

	private bool 丄丄上丅万丞丁丗上() { }

	[CompilerGenerated]
	internal void 丄丝丆丑丏七丘丅不(Action<GameObject> 丞丟丟上七丗不下丐) { }

	internal void 丈七丛丟丏丛不丙丘(GameObject 且丄丐丄丒丌东丙万) { }

	internal static Vector3 不世不丅下世丏丝丌(Vector3 丑丐丑且与丘丂丞万, float 丐丟七丘七丅且七丙) { }

	internal List<T> 与上丞丝专业丟丆丌() { }

	private GameObject 丐且丟丝丝丗丟丒丒(SquareFieldCellSize 专丗丐丞丆丂丆世丁) { }

	internal void 丒三丕丛专与下业丑(SquareFieldCell 丐下丝丁丁丏丆万丁, Vector3 丝不丗丙丏丌万丌丂) { }

	internal bool 丒世业丗专且下与专() { }

	internal void 专丑丆且丛业丞七丂(GameObject 且丄丐丄丒丌东丙万) { }

	internal void 且与七丂万业丒三丕(Vector3 下且丝丐丟丄丅三万, SquareFieldCellSize 专丗丐丞丆丂丆世丁, int 丞与丘丈丈丗丌丟丑, PlaceableItemSettings 丏丆业业丘东下三丁) { }

	internal void 世丙上丄专丘丆丂专(Vector3 丐万三东丄丞丑丅专) { }

	internal PlaceableItemSettings 世东七丌上业丗丘丘() { }

	internal bool 丘丐丗丛上业丗七世(bool 且万丄万丐且万专丆) { }

	internal void 丘世世业丌下万业丒() { }

	internal void 业丒一下丅丑丙丂丈() { }

	internal void 东丄丅丛三丗万丂一() { }

	[CompilerGenerated]
	internal void 东丐丕丟世上业丞丏(Action<GameObject> 丞丟丟上七丗不下丐) { }

	internal void 丞七专丒丐丂丐万不(Vector3 下且丝丐丟丄丅三万, SquareFieldCellSize 专丗丐丞丆丂丆世丁, int 丞与丘丈丈丗丌丟丑, PlaceableItemSettings 丏丆业业丘东下三丁) { }

}
