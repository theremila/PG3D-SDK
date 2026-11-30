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
	private sealed class 万上丑丄且一且三丘
	{
		public Nullable<CategoryNames> itemCategory; //Field offset: 0x10

		public 万上丑丄且一且三丘() { }

		internal bool 丄丒万丐丐丗一丑专(PositionDescription c) { }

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
	private Vector3 世丝丛与且三上丕丝; //Field offset: 0x74
	private Quaternion 不不丕丟丗丌丈东丛; //Field offset: 0x80
	private Vector3 丂不丏不上七丐丄丈; //Field offset: 0x90

	public UICharacterPositionModyfier() { }

	private void OnEnable() { }

	public void SetPosition(Nullable<CategoryNames> 丕丈丞丐丆丙丛丁专, string 丟东不万上不丌丆且 = null) { }

	private void Update() { }

	private void 三丌世上丂丕丌上下(Vector3 丝不丗丙丏丌万丌丂, Quaternion 丒七丂专东丝丄丛与, Vector3 丂不丆丏丏一专丁丏) { }

}
