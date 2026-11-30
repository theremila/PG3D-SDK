//Type is in global namespace

public class ConsumableTouchButton : TouchButton
{
	private static ConsumableTouchButton 丈丕丆丟东丆丟下一; //Field offset: 0x0
	public UITexture duration; //Field offset: 0x88
	public UITexture cooldown; //Field offset: 0x90
	public GameObject cooldownEnds; //Field offset: 0x98
	[SerializeField]
	private UIBasicSprite consumableIcon; //Field offset: 0xA0
	[SerializeField]
	private 丛丆丕业不三丂专丁 type; //Field offset: 0xA8
	[SerializeField]
	private UILabel amountLabel; //Field offset: 0xB0
	[SerializeField]
	private GameObject iconEmpty; //Field offset: 0xB8
	[SerializeField]
	private GameObject iconConsumable; //Field offset: 0xC0
	[SerializeField]
	private GameObject stateUsing; //Field offset: 0xC8
	[SerializeField]
	private GameObject stateBlocked; //Field offset: 0xD0
	[SerializeField]
	private GameObject stateInterrupted; //Field offset: 0xD8
	[SerializeField]
	private UITexture usingProgress; //Field offset: 0xE0
	private bool 世丗下东丘丙且专东; //Field offset: 0xE8
	private bool 丕下丙世丘且丄且丌; //Field offset: 0xE9
	private bool 万不丄一东丆三丙丄; //Field offset: 0xEA
	private GadgetCategory 丛丄丏丛丟丐不丞丐; //Field offset: 0xEC
	public GameObject cantUseConsumableObj; //Field offset: 0xF0
	private int 丂丙丈与七专七与丘; //Field offset: 0xF8
	[HideInInspector]
	public bool canShowSniperHint; //Field offset: 0xFC
	private bool 丞丆上与丟一七丑丑; //Field offset: 0xFD

	public UIBasicSprite 下世丌丝丆三七世丙
	{
		 get { } //Length: 119
	}

	private bool 丛世丗丞丑上且丄丙
	{
		private get { } //Length: 90
		private set { } //Length: 147
	}

	public ConsumableTouchButton() { }

	public virtual void ButtonUpdate() { }

	public virtual bool CanPress() { }

	public void DeactivateConsumableButton() { }

	public UIBasicSprite get_ConsumableIcon() { }

	public virtual bool IsActive() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual bool OnPress(bool 丆世丆丒不丟丝不丌, Vector3 三三丟丝丕丝上丕专) { }

	public virtual void OnPressed(bool 上丘东丕且不丝下万) { }

	public bool Press(bool 丆世丆丒不丟丝不丌) { }

	public virtual void Reset() { }

	internal void 丌七丙丑不七七与万(Texture 丈下下下七丛丞东三, 东丏丘世丏三丐三丘 世丐丗丙丙丒丒丏丄, GadgetCategory 丛丄丏丛丟丐不丞丐) { }

	private void 丙丂丗世丙丝丏丕丐(bool 丞丟丟上七丗不下丐) { }

	private bool 东不世丂世三丌丆丝() { }

	private void 丟丕丆丑与专七丌丝(七丐世下丑丆丁丛丕 丗丏且上七丑丂丒专, 丗万丘丝丈丕七一一 不丌丕三丛丘万丙丐) { }

}
