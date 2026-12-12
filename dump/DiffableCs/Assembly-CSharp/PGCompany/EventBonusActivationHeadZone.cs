namespace PGCompany;

public class EventBonusActivationHeadZone : EventBonusHeadZone, 丌三业丗丞与丕下丅
{
	public enum 丐丂且丄丕丞不东丘 : byte
	{
		Off = 1,
		Activation = 2,
		Activated = 3,
		Reload = 4,
	}

	[CompilerGenerated]
	private static Action<EventBonusActivationHeadZone, 丐丂且丄丕丞不东丘> 东三丛一不丘三丈丞; //Field offset: 0x0
	[SerializeField]
	private float radiusActivation; //Field offset: 0x38
	[SerializeField]
	private GameObject offEffect; //Field offset: 0x40
	[SerializeField]
	private GameObject activationEffect; //Field offset: 0x48
	[SerializeField]
	private GameObject activatedEffect; //Field offset: 0x50
	[SerializeField]
	private GameObject reloadEffect; //Field offset: 0x58
	private 丐丂且丄丕丞不东丘 丒且丏丂东丁丆丏丞; //Field offset: 0x60
	private double 丂丂丄下丌下专七丐; //Field offset: 0x68
	private double 丐丏专丏世丌专一丁; //Field offset: 0x70
	private 丛三且丞世丁丈丈丈 丕不丗丌丗三丈丞业; //Field offset: 0x78

	internal static event Action<EventBonusActivationHeadZone, 丐丂且丄丕丞不东丘> 东三丛一不丘三丈丞
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal double 七丞丐不丒丏万丘丘
	{
		internal get { } //Length: 6
	}

	public EventBonusActivationHeadZone() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	protected virtual void 一丑丙丑世且丂东丟() { }

	private void 丄丄丏丅丂丌丌一七() { }

	[CompilerGenerated]
	internal static void 丆一与丆丑丆业丈下(Action<EventBonusActivationHeadZone, 丐丂且丄丕丞不东丘> 丞丟丙丅下万丒丙七) { }

	internal bool 丆一东丆丙丁丝与丁() { }

	internal void 丌丆丞丗丒丛与丆丘(bool 丝丈丒丑丕丕世三上 = false) { }

	internal bool 与丈专七丌丗一丂丌(float 丅不七丛丁丒丗丄丅, out float 丗丘丕丁上不不万业) { }

	private void 丏丆丒丘三丑丙不丑(丐丂且丄丕丞不东丘 丒丕三丗七且丑丄且, double 丟专丛丞丘一丙丏且) { }

	internal double 丏三丘丛世丁七丘与() { }

	[CompilerGenerated]
	internal static void 丛丘丆一丛丑且丒丘(Action<EventBonusActivationHeadZone, 丐丂且丄丕丞不东丘> 丞丟丙丅下万丒丙七) { }

}
