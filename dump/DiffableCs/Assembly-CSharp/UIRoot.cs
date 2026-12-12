//Type is in global namespace

[AddComponentMenu("NGUI/UI/Root")]
[ExecuteInEditMode]
public class UIRoot : MonoBehaviour
{
	internal enum 丗丈丄不丗丂丌丕丁 : int
	{
		Fit = 0,
		Fill = 1,
		FitWidth = 2,
		FitHeight = 3,
	}

	internal enum 丛三丅三丗三丘丐丆 : int
	{
		Flexible = 0,
		Constrained = 1,
		ConstrainedOnMobiles = 2,
	}

	public static List<UIRoot> list; //Field offset: 0x0
	internal static Dictionary<Transform, UIPanel> 专丐丁专万东丗丞上; //Field offset: 0x8
	internal static Dictionary<Transform, UIWidget> 丒丂丙丛丞丈丐专丝; //Field offset: 0x10
	public 丛三丅三丗三丘丐丆 scalingStyle; //Field offset: 0x20
	public int manualWidth; //Field offset: 0x24
	public int manualHeight; //Field offset: 0x28
	public int minimumHeight; //Field offset: 0x2C
	public int maximumHeight; //Field offset: 0x30
	public bool fitWidth; //Field offset: 0x34
	public bool fitHeight; //Field offset: 0x35
	public bool adjustByDPI; //Field offset: 0x36
	public bool shrinkPortraitUI; //Field offset: 0x37
	private Transform 七三业专丙丄丝上丈; //Field offset: 0x38

	public float 丄丝七不丛丐丏丅丄
	{
		 get { } //Length: 279
	}

	public 丗丈丄不丗丂丌丕丁 丅丅丒丝万丄丒丄丒
	{
		 get { } //Length: 39
	}

	public int 丐七丗丙万丝丏世七
	{
		 get { } //Length: 396
	}

	public 丛三丅三丗三丘丐丆 丕且丙东七丙专丞且
	{
		 get { } //Length: 11
	}

	private static UIRoot() { }

	public UIRoot() { }

	protected override void Awake() { }

	public static void Broadcast(string 丅与丕丐丛丛丙丌世) { }

	public static void Broadcast(string 丅与丕丐丛丛丙丌世, object 七丒不世万三与丙丌) { }

	public int get_activeHeight() { }

	public 丛三丅三丗三丘丐丆 get_activeScaling() { }

	public 丗丈丄不丗丂丌丕丁 get_constraint() { }

	public float get_pixelSizeAdjustment() { }

	public static float GetPixelSizeAdjustment(GameObject 丂丄丝丂业一丝丆丟) { }

	public float GetPixelSizeAdjustment(int 丟且丗与丙丛七丗万) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void Start() { }

	private void Update() { }

	public void UpdateScale(bool 丕丈世丄丑专丒丟丆 = true) { }

}
