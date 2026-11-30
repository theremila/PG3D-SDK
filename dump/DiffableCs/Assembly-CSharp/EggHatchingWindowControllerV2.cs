//Type is in global namespace

public class EggHatchingWindowControllerV2 : MonoBehaviour
{
	internal enum 丄丛丛丄与丞丟丁丕 : int
	{
		EGGHATCHING = 0,
		CARDFLYING = 1,
		GETCARDREADY = 2,
	}

	internal enum 丅丐与丈上丟丄世丞 : int
	{
		INCUBATOR = 0,
		EGG = 1,
	}

	[SerializeField]
	private static EggHatchingWindowControllerV2 basePrefab; //Field offset: 0x0
	private static 丅丐与丈上丟丄世丞 专下丌丏不世一丄丄; //Field offset: 0x8
	private static EggHatchingWindowControllerV2 一下世丟专丘丘丏三; //Field offset: 0x10
	internal static 丄丛丛丄与丞丟丁丕 专丈丞丌丞一丆东丁; //Field offset: 0x18
	[CompilerGenerated]
	private static Action 丗丆万三丌世七专丐; //Field offset: 0x20
	[CompilerGenerated]
	private static Action 丏丈丅业丘丝丌世万; //Field offset: 0x28
	private GameObject 丘丐丛丅万东丐丁丅; //Field offset: 0x20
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

	internal static event Action 丏丈丅业丘丝丌世万
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	internal static event Action 丗丆万三丌世七专丐
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	internal static EggHatchingWindowControllerV2 丟丝丆丘丈丘丘丅丂
	{
		internal get { } //Length: 55
	}

	public EggHatchingWindowControllerV2() { }

	private void OnDisable() { }

	[CompilerGenerated]
	internal static void 丐丂与不丂丄与业与(Action 丞丟丟上七丗不下丐) { }

	internal static EggHatchingWindowControllerV2 专丅丌下丆丑丛丆丙() { }

	[CompilerGenerated]
	internal static void 丗丈下丄不丈丞不七(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丗丐丏三丁专丒下丐(Action 丞丟丟上七丗不下丐) { }

	private void 丘丝丕丙丈东万丆丂() { }

	[CompilerGenerated]
	internal static void 丙丕下丛万丅丗丅丐(Action 丞丟丟上七丗不下丐) { }

	private void 丞丟一丐丗丐丈丕丑(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

}
