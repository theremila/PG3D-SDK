//Type is in global namespace

[AddComponentMenu("NGUI/UI/Input Field")]
public class UIInput : MonoBehaviour
{
	internal sealed class 丄丕丌与与丙丛丁丅 : MulticastDelegate
	{

		public 丄丕丌与与丙丛丁丅(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(string 丘业丑丕丕丅丙与不, int 丌丆东业丕业上丅丂, char 丏丅丗且下且丛业丆, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override char EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override char Invoke(string 丘业丑丕丕丅丙与不, int 丌丆东业丕业上丅丂, char 丏丅丗且下且丛业丆) { }

	}

	internal enum 丆专下丑业万丞丞丞 : int
	{
		Default = 0,
		Submit = 1,
		NewLine = 2,
	}

	internal enum 三丆丟与东丟丝且丛 : int
	{
		None = 0,
		Integer = 1,
		Float = 2,
		Alphanumeric = 3,
		Username = 4,
		Name = 5,
		Filename = 6,
		ValidateSpaces = 7,
	}

	internal enum 下专七丗一下丆且丈 : int
	{
		Default = 0,
		ASCIICapable = 1,
		NumbersAndPunctuation = 2,
		URL = 3,
		NumberPad = 4,
		PhonePad = 5,
		NamePhonePad = 6,
		EmailAddress = 7,
	}

	internal enum 丕七丙丄丅丆丅丐丄 : int
	{
		Standard = 0,
		AutoCorrect = 1,
		Password = 2,
	}

	public static UIInput current; //Field offset: 0x0
	public static UIInput selection; //Field offset: 0x8
	protected static int 东丘丐丑丌丟上丐丏; //Field offset: 0x10
	protected static string 丛万丅丆业丅丘丁丏; //Field offset: 0x18
	private static int 下万丟专万下丒丁且; //Field offset: 0x20
	[CompilerGenerated]
	private Action 不丙万丏丕丘丐丛丅; //Field offset: 0x20
	[CompilerGenerated]
	private Action 业丟丙一一丘丝丝丛; //Field offset: 0x28
	public UILabel label; //Field offset: 0x30
	public 丕七丙丄丅丆丅丐丄 inputType; //Field offset: 0x38
	public 丆专下丑业万丞丞丞 onReturnKey; //Field offset: 0x3C
	public 下专七丗一下丆且丈 keyboardType; //Field offset: 0x40
	public bool hideInput; //Field offset: 0x44
	public bool selectAllTextOnFocus; //Field offset: 0x45
	public 三丆丟与东丟丝且丛 validation; //Field offset: 0x48
	public int characterLimit; //Field offset: 0x4C
	public string savedAs; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private GameObject selectOnTab; //Field offset: 0x58
	public Color activeTextColor; //Field offset: 0x60
	public Color caretColor; //Field offset: 0x70
	public Color selectionColor; //Field offset: 0x80
	public List<EventDelegate> onSubmit; //Field offset: 0x90
	public List<EventDelegate> onChange; //Field offset: 0x98
	public 丄丕丌与与丙丛丁丅 onValidate; //Field offset: 0xA0
	[HideInInspector]
	[SerializeField]
	protected string mValue; //Field offset: 0xA8
	protected string 丝三三丑业丛丌丙丆; //Field offset: 0xB0
	protected Color 下丌丙丈丑丝一丛丌; //Field offset: 0xB8
	protected float 业丑丌丅丛业且与且; //Field offset: 0xC8
	protected bool 丗丕丒丕丟丌三七三; //Field offset: 0xCC
	protected 丒七丝世丁丑丑丅专 且丙丙丁丛丙丆东丌; //Field offset: 0xD0
	protected bool 丞丟丗东上丐丆丂丒; //Field offset: 0xD4
	protected int 且丁丙丙丄七与丈丘; //Field offset: 0xD8
	protected int 丙丅与丄丆丝丛丟东; //Field offset: 0xDC
	protected UITexture 专丞丛丈东专丌上丅; //Field offset: 0xE0
	protected UITexture 下丕丘丝丗三三丕丆; //Field offset: 0xE8
	protected Texture2D 不丑丟东下七业丐丞; //Field offset: 0xF0
	protected float 丝丏丝与丁丘丄不万; //Field offset: 0xF8
	protected float 丗专丈下一丅丐丈丆; //Field offset: 0xFC
	protected string 丘丞丆与且丑上丄丙; //Field offset: 0x100
	protected int 丑一丘丂丘丈丘丅丂; //Field offset: 0x108
	protected int 丁业一与丘上丝世丕; //Field offset: 0x10C
	private Char[] 不丒三丕与三丛丅丕; //Field offset: 0x110
	private UIInputOnGUI 丘丗七丛上丅丆不且; //Field offset: 0x118
	private UICamera 丄丄丌东丝丏丙丄丛; //Field offset: 0x120
	private bool 与世丑世丅丂东丁丏; //Field offset: 0x128

	public event Action 不丙万丏丕丘丐丛丅
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 业丟丙一一丘丝丝丛
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool 一丝丏丌丒丄丛业丈
	{
		 get { } //Length: 141
	}

	public bool 丅丌丌丈万业丆且七
	{
		 get { } //Length: 140
		 set { } //Length: 153
	}

	public UITexture 丈丞七丟丝上下七丅
	{
		 get { } //Length: 8
	}

	public string 上专丌丆世丕丄且东
	{
		 get { } //Length: 51
		 set { } //Length: 74
	}

	public int 上丞丈丆丙丗且丘丗
	{
		 get { } //Length: 77
		 set { } //Length: 53
	}

	[Obsolete("Use UIInput.isSelected instead")]
	public bool 不业业丏不丅下丌七
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public int 与丄丌且丁下丐丁丄
	{
		 get { } //Length: 77
		 set { } //Length: 53
	}

	public Color 专丏丂丆丞一丕七不
	{
		 get { } //Length: 59
		 set { } //Length: 83
	}

	[Obsolete("Use UIInput.value instead")]
	public string 丘业丑丕丕丅丙与不
	{
		 get { } //Length: 51
		 set { } //Length: 8
	}

	public string 丞丟丙丅下万丒丙七
	{
		 get { } //Length: 51
		 set { } //Length: 543
	}

	public int 丟丒专业不丐丝三一
	{
		 get { } //Length: 77
		 set { } //Length: 53
	}

	private static UIInput() { }

	public UIInput() { }

	[CompilerGenerated]
	public void add_onDeselect(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_onSelect(Action 丞丟丙丅下万丒丙七) { }

	public UITexture get_caret() { }

	public int get_cursorPosition() { }

	public Color get_defaultColor() { }

	public string get_defaultText() { }

	public bool get_inputShouldBeHidden() { }

	public bool get_isSelected() { }

	public bool get_selected() { }

	public int get_selectionEnd() { }

	public int get_selectionStart() { }

	public string get_text() { }

	public string get_value() { }

	public void LoadValue() { }

	private void OnDisable() { }

	protected override void OnDrag(Vector2 一丏上丌丈丈丘万丁) { }

	private void OnKey(KeyCode 丁丑上丌下专丈一丆) { }

	protected override void OnPress(bool 丁丟丗丏丑丙七丑不) { }

	protected override void OnSelect(bool 丅丌丌丈万业丆且七) { }

	public override bool ProcessEvent(Event 丈丟丏丛世丅丕东专) { }

	[CompilerGenerated]
	public void remove_onDeselect(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_onSelect(Action 丞丟丙丅下万丒丙七) { }

	public void RemoveFocus() { }

	public void SaveValue() { }

	public void set_cursorPosition(int 丞丟丙丅下万丒丙七) { }

	public void set_defaultColor(Color 丞丟丙丅下万丒丙七) { }

	public void set_defaultText(string 丞丟丙丅下万丒丙七) { }

	public void set_isSelected(bool 丞丟丙丅下万丒丙七) { }

	public void set_selected(bool 丞丟丙丅下万丒丙七) { }

	public void set_selectionEnd(int 丞丟丙丅下万丒丙七) { }

	public void set_selectionStart(int 丞丟丙丅下万丒丙七) { }

	public void set_text(string 丞丟丙丅下万丒丙七) { }

	public void set_value(string 丞丟丙丅下万丒丙七) { }

	private void Start() { }

	public override void Submit() { }

	protected override void Update() { }

	public void UpdateLabel() { }

	public string Validate(string 丟不丏丐三丈丏不业) { }

	protected override void 一且与丅下三丐丄丑(string 丘业丑丕丕丅丙与不) { }

	protected string 丂丁丑丗丐上丆不万() { }

	protected char 下丆丙一东丑丒丘一(string 丘业丑丕丕丅丙与不, int 丌丅与丙丈三丟不三, char 七丅丟丕丗丘丆东丅) { }

	protected void 不万且丄与且丂丙丄() { }

	protected void 丒丕业丅丄三丕丛丞(string 丟不丏丐三丈丏不业) { }

	protected void 丒丘丌东丝丑丗丈上() { }

	protected int 专且丐万丐丞丙万万() { }

	protected string 专世丄七丈专且丌丄() { }

	protected override void 世丐丄丘三业丗丝且() { }

	protected string 丘丄世丏丐丌丘丏不() { }

	protected void 丛丝万不丙丄丙七与() { }

	protected void 丛丞专丕七一丗且丒() { }

	protected void 丝丞丄下丝且丞丙丒() { }

}
