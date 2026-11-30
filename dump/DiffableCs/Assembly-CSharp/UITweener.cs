//Type is in global namespace

public abstract class UITweener : MonoBehaviour
{
	internal enum 丄不下丌丁世万下丂 : int
	{
		Once = 0,
		Loop = 1,
		PingPong = 2,
	}

	internal enum 东丕与丗万下丘丅丂 : int
	{
		Linear = 0,
		EaseIn = 1,
		EaseOut = 2,
		EaseInOut = 3,
		BounceIn = 4,
		BounceOut = 5,
	}

	public static UITweener current; //Field offset: 0x0
	[HideInInspector]
	public 东丕与丗万下丘丅丂 method; //Field offset: 0x20
	[HideInInspector]
	public 丄不下丌丁世万下丂 style; //Field offset: 0x24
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
	private bool 丈丑丂丑万丁业七世; //Field offset: 0x60
	private float 丕不丘业业丛丘丂丏; //Field offset: 0x64
	private float 丐上丘丞丏世丝丆丐; //Field offset: 0x68
	private float 丅丛丅三专丝丕七一; //Field offset: 0x6C
	private float 业下业不丒丞万且七; //Field offset: 0x70
	private List<EventDelegate> 万丞丕东不不丗丅丙; //Field offset: 0x78

	public float 不丈与且丟七东丟上
	{
		 get { } //Length: 6
		 set { } //Length: 33
	}

	public 且上丕东丟万东丁业 丐万三东丄丞丑丅专
	{
		 get { } //Length: 109
	}

	public float 丟丆丂七丕丄东丞专
	{
		 get { } //Length: 101
	}

	protected UITweener() { }

	public void AddOnFinished(EventDelegate 与丁丄专丑万一丂世) { }

	public void AddOnFinished(丌丈丙丕与丐东业丝 与丁丄专丑万一丂世) { }

	public static T Begin(GameObject 上且不丌万丒丛一丆, float 上丆丗丙丐丘丅丄丈) { }

	public float get_amountPerDelta() { }

	public 且上丕东丟万东丁业 get_direction() { }

	public float get_tweenFactor() { }

	private void OnDisable() { }

	public void Play(bool 世业业且业与丟不丛) { }

	[Obsolete("Use PlayForward() instead")]
	public void Play() { }

	public void PlayForward() { }

	public void PlayReverse() { }

	public void RemoveOnFinished(EventDelegate 与丁丄专丑万一丂世) { }

	private void Reset() { }

	public void ResetToBeginning() { }

	public override void ResetToEnd() { }

	public override void ResetToStert() { }

	public void Sample(float 三上丐丕丅且丘业且, bool 东丞丆业丒东七丑丒) { }

	public void set_tweenFactor(float 丞丟丟上七丗不下丐) { }

	public override void SetEndToCurrentValue() { }

	public void SetOnFinished(EventDelegate 与丁丄专丑万一丂世) { }

	public void SetOnFinished(丌丈丙丕与丐东业丝 与丁丄专丑万一丂世) { }

	public override void SetStartToCurrentValue() { }

	protected override void Start() { }

	public void Toggle() { }

	private void Update() { }

	protected abstract void 丌丅丆丘万丈七丞三(float 三上丐丕丅且丘业且, bool 东丞丆业丒东七丑丒) { }

	private float 世丑丛上丄丏丘丆不(float 世丑业丄东丁世丙丕) { }

}
