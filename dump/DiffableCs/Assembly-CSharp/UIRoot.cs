//Type is in global namespace

[AddComponentMenu("NGUI/UI/Root")]
[ExecuteInEditMode]
public class UIRoot : MonoBehaviour
{
	internal enum 丗丌且丅丌丝丛且丆 : int
	{
		Flexible = 0,
		Constrained = 1,
		ConstrainedOnMobiles = 2,
	}

	internal enum 业丙业丈丙三下丗丙 : int
	{
		Fit = 0,
		Fill = 1,
		FitWidth = 2,
		FitHeight = 3,
	}

	public static List<UIRoot> list; //Field offset: 0x0
	internal static Dictionary<Transform, UIPanel> 丕七丏万丐丒世丘丛; //Field offset: 0x8
	internal static Dictionary<Transform, UIWidget> 一丘一丟业丏丂丒丏; //Field offset: 0x10
	public 丗丌且丅丌丝丛且丆 scalingStyle; //Field offset: 0x20
	public int manualWidth; //Field offset: 0x24
	public int manualHeight; //Field offset: 0x28
	public int minimumHeight; //Field offset: 0x2C
	public int maximumHeight; //Field offset: 0x30
	public bool fitWidth; //Field offset: 0x34
	public bool fitHeight; //Field offset: 0x35
	public bool adjustByDPI; //Field offset: 0x36
	public bool shrinkPortraitUI; //Field offset: 0x37
	private Transform 七丘七丘丁丁专丄七; //Field offset: 0x38

	public 业丙业丈丙三下丗丙 丅丝丈且丂丗与丁下
	{
		 get { } //Length: 39
	}

	public 丗丌且丅丌丝丛且丆 上丑万丁万丒一万下
	{
		 get { } //Length: 11
	}

	public int 丕且丟万丕丛丒丑丝
	{
		 get { } //Length: 396
	}

	public float 世丟世丟丂丙丅丄丛
	{
		 get { } //Length: 279
	}

	private static UIRoot() { }

	public UIRoot() { }

	protected override void Awake() { }

	public static void Broadcast(string 三专丈丏专下丐丙与) { }

	public static void Broadcast(string 三专丈丏专下丐丙与, object 丝丛业丅丄且丏丑丏) { }

	public int get_activeHeight() { }

	public 丗丌且丅丌丝丛且丆 get_activeScaling() { }

	public 业丙业丈丙三下丗丙 get_constraint() { }

	public float get_pixelSizeAdjustment() { }

	public static float GetPixelSizeAdjustment(GameObject 上且不丌万丒丛一丆) { }

	public float GetPixelSizeAdjustment(int 丂丈丛世丒丟丐一不) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void Start() { }

	private void Update() { }

	public void UpdateScale(bool 丟丘丕丆万丙且世东 = true) { }

}
