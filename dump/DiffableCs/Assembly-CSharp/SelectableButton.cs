//Type is in global namespace

public class SelectableButton : MonoBehaviour
{
	public SelectableButtonController selectableButtonController; //Field offset: 0x20
	[CompilerGenerated]
	private Action 丌丕丗东丛丅丒丌与; //Field offset: 0x28
	[HideInInspector]
	public bool selected; //Field offset: 0x30
	[SerializeField]
	protected GameObject selectedBG; //Field offset: 0x38
	[SerializeField]
	protected GameObject notSelectedBG; //Field offset: 0x40
	[SerializeField]
	protected GameObject disabledBG; //Field offset: 0x48
	[SerializeField]
	protected UIWidget sizeWidget; //Field offset: 0x50
	[SerializeField]
	protected List<UIRect> rectsToUpdate; //Field offset: 0x58
	[SerializeField]
	protected Vector2 notSelectedSize; //Field offset: 0x60
	[SerializeField]
	protected Vector2 selectedSize; //Field offset: 0x68
	public TriggerEvent customCallback; //Field offset: 0x70
	public bool canInteract; //Field offset: 0x78

	public event Action 丌丕丗东丛丅丒丌与
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public SelectableButton() { }

	[CompilerGenerated]
	public void add_onSelect(Action 丞丟丟上七丗不下丐) { }

	public override void Disable() { }

	public override void Enable() { }

	public void InvokeCustomCallback() { }

	public override void OnClick() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	[CompilerGenerated]
	public void remove_onSelect(Action 丞丟丟上七丗不下丐) { }

	public override void Reset() { }

	public override void Select(bool 与丗万丆丒丈丗丕上) { }

	public override void Toggle(bool 丈丅丘丈丏且东下丑) { }

	public void U_OnClick() { }

	public override void UpdateSize() { }

}
