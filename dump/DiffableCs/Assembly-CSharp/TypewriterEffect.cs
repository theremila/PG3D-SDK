//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Typewriter Effect")]
[RequireComponent(typeof(UILabel))]
public class TypewriterEffect : MonoBehaviour
{
	private struct 丟上丈业世且丆丆丛
	{
		public int 丏丛七专三丕丆世一; //Field offset: 0x0
		public string 三上上丒东丘丝一丅; //Field offset: 0x8
		public float 丝上丏一与丘丅丞丈; //Field offset: 0x10

	}

	public static TypewriterEffect current; //Field offset: 0x0
	public int charsPerSecond; //Field offset: 0x20
	public float fadeInTime; //Field offset: 0x24
	public float delayOnPeriod; //Field offset: 0x28
	public float delayOnNewLine; //Field offset: 0x2C
	public UIScrollView scrollView; //Field offset: 0x30
	public bool keepFullDimensions; //Field offset: 0x38
	public List<EventDelegate> onFinished; //Field offset: 0x40
	private UILabel 丑专丕丅丒世丄上万; //Field offset: 0x48
	private string 丂丙丑丘丙丂上丗丞; //Field offset: 0x50
	private int 东丞丆丑三丒丐丂七; //Field offset: 0x58
	private float 丄丒丞丟丐丑丁世丑; //Field offset: 0x5C
	private bool 丆不丈丝丟上不丄丄; //Field offset: 0x60
	private bool 丕丁上丄丅万丏丌丌; //Field offset: 0x61
	private 丞丛与丝丒丆上丘不<丟上丈业世且丆丆丛> 丑万与丄丅丌东不万; //Field offset: 0x68

	public bool 东丂下丁丕丆丄一丒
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
