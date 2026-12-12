//Type is in global namespace

public abstract class UITweener : MonoBehaviour
{
	internal enum 上丕丁丈一丟一丑一 : int
	{
		Linear = 0,
		EaseIn = 1,
		EaseOut = 2,
		EaseInOut = 3,
		BounceIn = 4,
		BounceOut = 5,
	}

	internal enum 丑三丁丒东丒丞上不 : int
	{
		Once = 0,
		Loop = 1,
		PingPong = 2,
	}

	public static UITweener current; //Field offset: 0x0
	[HideInInspector]
	public 上丕丁丈一丟一丑一 method; //Field offset: 0x20
	[HideInInspector]
	public 丑三丁丒东丒丞上不 style; //Field offset: 0x24
	[HideInInspector]
	public AnimationCurve animationCurve; //Field offset: 0x28
	[HideInInspector]
	public bool ignoreTimeScale; //Field offset: 0x30
	[HideInInspector]
	public float delay; //Field offset: 0x34
	[HideInInspector]
	public float duration; //Field offset: 0x38
	[HideInInspector]
	public bool steeperCurves; //Field offset: 0x3C
	[HideInInspector]
	public int tweenGroup; //Field offset: 0x40
	[HideInInspector]
	public List<EventDelegate> onFinished; //Field offset: 0x48
	[HideInInspector]
	public GameObject eventReceiver; //Field offset: 0x50
	[HideInInspector]
	public string callWhenFinished; //Field offset: 0x58
	private bool 丈丅丑万世丘丏与丁; //Field offset: 0x60
	private float 丑一丆且丏与丛万且; //Field offset: 0x64
	private float 一丌与丟不丒丐丄丛; //Field offset: 0x68
	private float 且丟上丑下一丑万东; //Field offset: 0x6C
	private float 丘三七且丗丛丏不三; //Field offset: 0x70
	private List<EventDelegate> 丑东丟专丐丄一下七; //Field offset: 0x78

	public float 一丐东东丘业不丅丙
	{
		 get { } //Length: 101
	}

	public float 丗丟上丈三丈丒丅三
	{
		 get { } //Length: 6
		 set { } //Length: 33
	}

	public 上七七丑丂丌下丛丌 东丐丙丌七丄丝世丄
	{
		 get { } //Length: 109
	}

	protected UITweener() { }

	public void AddOnFinished(EventDelegate 上丞丅丐丒丈丆且丒) { }

	public void AddOnFinished(且丂与三七丕丗丟丘 上丞丅丐丒丈丆且丒) { }

	public static T Begin(GameObject 丂丄丝丂业一丝丆丟, float 丆丒丂上丌万丟丗丗) { }

	public float get_amountPerDelta() { }

	public 上七七丑丂丌下丛丌 get_direction() { }

	public float get_tweenFactor() { }

	private void OnDisable() { }

	public void Play(bool 丌丆业丟七丅丐丁专) { }

	[Obsolete("Use PlayForward() instead")]
	public void Play() { }

	public void PlayForward() { }

	public void PlayReverse() { }

	public void RemoveOnFinished(EventDelegate 上丞丅丐丒丈丆且丒) { }

	private void Reset() { }

	public void ResetToBeginning() { }

	public override void ResetToEnd() { }

	public override void ResetToStert() { }

	public void Sample(float 下丞下丙丛且丙丅丛, bool 丘且丆丆丒且三丕丟) { }

	public void set_tweenFactor(float 丞丟丙丅下万丒丙七) { }

	public override void SetEndToCurrentValue() { }

	public void SetOnFinished(EventDelegate 上丞丅丐丒丈丆且丒) { }

	public void SetOnFinished(且丂与三七丕丗丟丘 上丞丅丐丒丈丆且丒) { }

	public override void SetStartToCurrentValue() { }

	protected override void Start() { }

	public void Toggle() { }

	private void Update() { }

	private float 专丐丂万丐丂世世丄(float 丟不丏丐三丈丏不业) { }

	protected abstract void 世丆丑丛丗丒丅丁三(float 下丞下丙丛且丙丅丛, bool 丘且丆丆丒且三丕丟) { }

}
