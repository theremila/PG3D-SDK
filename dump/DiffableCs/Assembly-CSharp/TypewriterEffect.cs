//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Typewriter Effect")]
[RequireComponent(typeof(UILabel))]
public class TypewriterEffect : MonoBehaviour
{
	private struct 一东丌丝丈丗丐七丙
	{
		public int 东三丑丗丟丟丑丘与; //Field offset: 0x0
		public string 丘业丑丕丕丅丙与不; //Field offset: 0x8
		public float 丗丑丝丛不丄业丁万; //Field offset: 0x10

	}

	public static TypewriterEffect current; //Field offset: 0x0
	public int charsPerSecond; //Field offset: 0x20
	public float fadeInTime; //Field offset: 0x24
	public float delayOnPeriod; //Field offset: 0x28
	public float delayOnNewLine; //Field offset: 0x2C
	public UIScrollView scrollView; //Field offset: 0x30
	public bool keepFullDimensions; //Field offset: 0x38
	public List<EventDelegate> onFinished; //Field offset: 0x40
	private UILabel 上七丑专丄世丌丁丈; //Field offset: 0x48
	private string 丅丙丙下一业专丌东; //Field offset: 0x50
	private int 丕丙三下丝且万丗丂; //Field offset: 0x58
	private float 与东丄丒丝丝丌与业; //Field offset: 0x5C
	private bool 丏丄丘业世丁丆丛丂; //Field offset: 0x60
	private bool 业丈丅丛丄丂下丕丆; //Field offset: 0x61
	private 专丒三丂丘丞三三丂<一东丌丝丈丗丐七丙> 丐万丗七与丐专丁七; //Field offset: 0x68

	public bool 丅丐丛丛丞丟万丆丕
	{
		 get { } //Length: 5
	}

	public TypewriterEffect() { }

	public void Finish() { }

	public bool get_isActive() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ResetToBeginning() { }

	private void Update() { }

}
