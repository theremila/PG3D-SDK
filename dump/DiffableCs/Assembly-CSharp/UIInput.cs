//Type is in global namespace

[AddComponentMenu("NGUI/UI/Input Field")]
public class UIInput : MonoBehaviour
{
	internal enum 丌丄丛丁丏丅丛丌丈 : int
	{
		Standard = 0,
		AutoCorrect = 1,
		Password = 2,
	}

	internal sealed class 丌专丛丒丄业丄丐丟 : MulticastDelegate
	{

		public 丌专丛丒丄业丄丐丟(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(string 三上上丒东丘丝一丅, int 下丐专世丝丑丑三丅, char 上丑丛不专东丐丝丄, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override char EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override char Invoke(string 三上上丒东丘丝一丅, int 下丐专世丝丑丑三丅, char 上丑丛不专东丐丝丄) { }

	}

	internal enum 丏丁专下下七丁丌世 : int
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

	internal enum 业与专不丆世东丌丗 : int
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

	internal enum 丝一丗东丌丐丛丈丂 : int
	{
		Default = 0,
		Submit = 1,
		NewLine = 2,
	}

	public static UIInput current; //Field offset: 0x0
	public static UIInput selection; //Field offset: 0x8
	protected static int 且丒丝丛七丝丌三丂; //Field offset: 0x10
	protected static string 丒丁丆丘专万东丄上; //Field offset: 0x18
	private static int 丌丐下万万三丏丄丁; //Field offset: 0x20
	[CompilerGenerated]
	private Action 丌丕丗东丛丅丒丌与; //Field offset: 0x20
	[CompilerGenerated]
	private Action 不丞专丌丘丐万丒丟; //Field offset: 0x28
	public UILabel label; //Field offset: 0x30
	public 丌丄丛丁丏丅丛丌丈 inputType; //Field offset: 0x38
	public 丝一丗东丌丐丛丈丂 onReturnKey; //Field offset: 0x3C
	public 丏丁专下下七丁丌世 keyboardType; //Field offset: 0x40
	public bool hideInput; //Field offset: 0x44
	public bool selectAllTextOnFocus; //Field offset: 0x45
	public 业与专不丆世东丌丗 validation; //Field offset: 0x48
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
	public 丌专丛丒丄业丄丐丟 onValidate; //Field offset: 0xA0
	[HideInInspector]
	[SerializeField]
	protected string mValue; //Field offset: 0xA8
	protected string 下三下丒不专丌丟丒; //Field offset: 0xB0
	protected Color 专不丗不丗三万专丑; //Field offset: 0xB8
	protected float 丘一丘丞专丏丒不丌; //Field offset: 0xC8
	protected bool 丟丅丅下丂丒不丛丐; //Field offset: 0xCC
	protected 丅丆丝专丕丅丁丅七 丙丈丙丗丝丘丗万丒; //Field offset: 0xD0
	protected bool 丘丈下丘丘丂丘一丑; //Field offset: 0xD4
	protected int 专丆丏丄不丏丕丈丟; //Field offset: 0xD8
	protected int 丘业丈丘丘万丗三丗; //Field offset: 0xDC
	protected UITexture 东丟业丄一丄下且下; //Field offset: 0xE0
	protected UITexture 丒世与丐丏世丙丕丞; //Field offset: 0xE8
	protected Texture2D 专不七专丑上丑丂丝; //Field offset: 0xF0
	protected float 一下丛丒丆丅与万丘; //Field offset: 0xF8
	protected float 丅丒丐丑丕丏丛丕丟; //Field offset: 0xFC
	protected string 丁与上七丟下丘一且; //Field offset: 0x100
	protected int 丟丙丌下丌丆丁与丞; //Field offset: 0x108
	protected int 丛三丌丈丞丌丑丒丐; //Field offset: 0x10C
	private Char[] 与丞三丝与丅丐三世; //Field offset: 0x110
	private UIInputOnGUI 一丅丟与下丈丗丙丗; //Field offset: 0x118
	private UICamera 丁丞丁七丂丈东丅业; //Field offset: 0x120
	private bool 丛丘丏丑世丂丕丗丞; //Field offset: 0x128

	public event Action 丌丕丗东丛丅丒丌与
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 不丞专丌丘丐万丒丟
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool 丄且丝丘丑丏丝丈丅
	{
		 get { } //Length: 140
		 set { } //Length: 153
	}

	public int 万丅丕上与一丕下丝
	{
		 get { } //Length: 77
		 set { } //Length: 53
	}

	[Obsolete("Use UIInput.value instead")]
	public string 三上上丒东丘丝一丅
	{
		 get { } //Length: 51
		 set { } //Length: 8
	}

	public UITexture 上丂丂丙丐丟东丂世
	{
		 get { } //Length: 8
	}

	public string 丐丂东丈丌丝万上丒
	{
		 get { } //Length: 51
		 set { } //Length: 74
	}

	[Obsolete("Use UIInput.isSelected instead")]
	public bool 丑上七丁万丙不丈丟
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public bool 丑丝丁业与世东三且
	{
		 get { } //Length: 141
	}

	public int 丒上与丒一丝上丌丝
	{
		 get { } //Length: 77
		 set { } //Length: 53
	}

	public int 世丐三丅丌丘与丂丑
	{
		 get { } //Length: 77
		 set { } //Length: 53
	}

	public Color 丞丛与上丙丒东一丘
	{
		 get { } //Length: 59
		 set { } //Length: 83
	}

	public string 丞丟丟上七丗不下丐
	{
		 get { } //Length: 51
		 set { } //Length: 463
	}

	private static UIInput() { }

	public UIInput() { }

	[CompilerGenerated]
	public void add_onDeselect(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_onSelect(Action 丞丟丟上七丗不下丐) { }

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

	protected override void OnDrag(Vector2 丏丟七东上上且丑且) { }

	private void OnKey(KeyCode 丞丝丒万丄上丒丅丑) { }

	protected override void OnPress(bool 丅丅丏丟七丐下丘丘) { }

	protected override void OnSelect(bool 丄且丝丘丑丏丝丈丅) { }

	public override bool ProcessEvent(Event 丑三丗丝业专丟丌丏) { }

	[CompilerGenerated]
	public void remove_onDeselect(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_onSelect(Action 丞丟丟上七丗不下丐) { }

	public void RemoveFocus() { }

	public void SaveValue() { }

	public void set_cursorPosition(int 丞丟丟上七丗不下丐) { }

	public void set_defaultColor(Color 丞丟丟上七丗不下丐) { }

	public void set_defaultText(string 丞丟丟上七丗不下丐) { }

	public void set_isSelected(bool 丞丟丟上七丗不下丐) { }

	public void set_selected(bool 丞丟丟上七丗不下丐) { }

	public void set_selectionEnd(int 丞丟丟上七丗不下丐) { }

	public void set_selectionStart(int 丞丟丟上七丗不下丐) { }

	public void set_text(string 丞丟丟上七丗不下丐) { }

	public void set_value(string 丞丟丟上七丗不下丐) { }

	private void Start() { }

	public override void Submit() { }

	protected override void Update() { }

	public void UpdateLabel() { }

	public string Validate(string 世丑业丄东丁世丙丕) { }

	protected void 丅丗不丗丗丟丌不七() { }

	protected string 三万万丑东上三丐丅() { }

	protected void 丌丂丅丄丁丌丑世上() { }

	protected override void 丏不丅三七丆丆丂丄() { }

	protected void 丒与下不不丑丆世丙() { }

	protected string 专下丟丄七丄上丁万() { }

	protected string 专世业一三丁丄七丛() { }

	protected char 丕丏丅丈三丗丞丝专(string 三上上丒东丘丝一丅, int 丝不丗丙丏丌万丌丂, char 丏与丟丛专丟丌万丆) { }

	protected void 东七丄业丝丙下丑下() { }

	protected void 东不丞东丂不丄不丕() { }

	protected void 丝业万丌一丘七丂丒(string 世丑业丄东丁世丙丕) { }

	protected int 丞丁丞业上丅丟丞丂() { }

	protected override void 丟丝丏与丑三东不丐(string 三上上丒东丘丝一丅) { }

}
