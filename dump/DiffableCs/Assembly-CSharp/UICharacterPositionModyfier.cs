//Type is in global namespace

internal sealed class UICharacterPositionModyfier : PGBehaviour
{
	internal class PositionDescription
	{
		[SerializeField]
		public CategoryNames Category; //Field offset: 0x10
		[SerializeField]
		public Transform Trans; //Field offset: 0x18

		public PositionDescription() { }

	}

	[CompilerGenerated]
	private sealed class 丄上世丙一丝丟丗东
	{
		public Nullable<CategoryNames> itemCategory; //Field offset: 0x10

		public 丄上世丙一丝丟丗东() { }

		internal bool 三东三三丒丁丟且丗(PositionDescription c) { }

	}

	[SerializeField]
	private float lerpParam; //Field offset: 0x50
	[SerializeField]
	private Transform basePoint; //Field offset: 0x58
	[SerializeField]
	private StoreCharacterHelper storeCharacterHelper; //Field offset: 0x60
	[SerializeField]
	private List<PositionDescription> _positions; //Field offset: 0x68
	[SerializeField]
	private bool moveOnEnable; //Field offset: 0x70
	[SerializeField]
	private bool useBPoffset; //Field offset: 0x71
	private Vector3 丂万丑丑不丛丄丗丟; //Field offset: 0x74
	private Quaternion 丙丅丑丞丄丁丌专丛; //Field offset: 0x80
	private Vector3 丄丒丌专三丛七丅丙; //Field offset: 0x90

	public UICharacterPositionModyfier() { }

	private void OnEnable() { }

	public void SetPosition(Nullable<CategoryNames> 丌世丄上丅丐上丛丑, string 丂不七丄世万丁丆世 = null) { }

	private void Update() { }

	private void 丘丛丟丈不专不丌丆(Vector3 丌丅与丙丈三丟不三, Quaternion 下上丑丝丘丌且丈不, Vector3 丏上丗七丙丈下丑上) { }

}
