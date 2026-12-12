//Type is in global namespace

public class EggHatchingWindowControllerV2 : MonoBehaviour
{
	internal enum 丗与丁丅丆丁上东专 : int
	{
		INCUBATOR = 0,
		EGG = 1,
	}

	internal enum 丝丐丂丑万丌丆丑丝 : int
	{
		EGGHATCHING = 0,
		CARDFLYING = 1,
		GETCARDREADY = 2,
	}

	[SerializeField]
	private static EggHatchingWindowControllerV2 basePrefab; //Field offset: 0x0
	private static 丗与丁丅丆丁上东专 丝丅且丄丆丞丒丏三; //Field offset: 0x8
	private static EggHatchingWindowControllerV2 一丆业三丆不且丐世; //Field offset: 0x10
	internal static 丝丐丂丑万丌丆丑丝 丗业专丐丂七丏业丈; //Field offset: 0x18
	[CompilerGenerated]
	private static Action 丏丗丙丐与丐专丆丕; //Field offset: 0x20
	[CompilerGenerated]
	private static Action 专三丘且丌丝丈上丟; //Field offset: 0x28
	private GameObject 丁世丕与丞丗丘世不; //Field offset: 0x20
	[SerializeField]
	private Transform eggPoint; //Field offset: 0x28
	[SerializeField]
	private GameObject eggPrefabModel; //Field offset: 0x30
	[SerializeField]
	private EggIncubator3dController incubator3d; //Field offset: 0x38
	[SerializeField]
	private Animator petCardAnimation; //Field offset: 0x40
	[SerializeField]
	private List<PetCardController> petCardList; //Field offset: 0x48
	[SerializeField]
	private GameObject quad; //Field offset: 0x50
	[SerializeField]
	private GameObject quadInstantly; //Field offset: 0x58
	[SerializeField]
	private GameObject tapToClose; //Field offset: 0x60

	internal static event Action 丏丗丙丐与丐专丆丕
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	internal static event Action 专三丘且丌丝丈上丟
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	internal static EggHatchingWindowControllerV2 丁丗七业丄与专专丝
	{
		internal get { } //Length: 55
	}

	public EggHatchingWindowControllerV2() { }

	private void OnDisable() { }

	private void 一丞世一丐丄东丒东() { }

	[CompilerGenerated]
	internal static void 丅东东丕万丆丅丟丒(Action 丞丟丙丅下万丒丙七) { }

	internal static EggHatchingWindowControllerV2 三东丌上三丘一丛丕() { }

	private void 上丌丗世丈东丁世丗(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	internal static void 丑丒丌丒下上世丙丕(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丒丁上丅丘专上丌东(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丞丞丏丁万不丞东且(Action 丞丟丙丅下万丒丙七) { }

}
