//Type is in global namespace

[AddComponentMenu("NGUI/UI/Text List")]
public class UITextListEdit : MonoBehaviour
{
	internal class 丈与下业丞丏丒一丗
	{
		public String[] 丞丝上丐丏与丏七丙; //Field offset: 0x10
		public string 丘业丑丕丕丅丙与不; //Field offset: 0x18

		public 丈与下业丞丏丒一丗() { }

	}

	internal enum 丑三丁丒东丒丞上不 : int
	{
		Text = 0,
		Chat = 1,
	}

	public int maxEntries; //Field offset: 0x20
	public float maxHeight; //Field offset: 0x24
	public float maxWidth; //Field offset: 0x28
	protected List<丈与下业丞丏丒一丗> 丞丂专丞丅与丆丌上; //Field offset: 0x30
	protected float 业丅丏丆丝一丝丛丛; //Field offset: 0x38
	protected bool 丕七丕万丈丛下东丆; //Field offset: 0x3C
	protected Char[] 且业一丗丏且丑丆丏; //Field offset: 0x40
	protected int 丒丒上丘三上丟丂且; //Field offset: 0x48
	public 丑三丁丒东丒丞上不 style; //Field offset: 0x4C
	public bool supportScrollWheel; //Field offset: 0x50
	public UILabel textLabel; //Field offset: 0x58

	public UITextListEdit() { }

	public void Add(string 丘业丑丕丕丅丙与不) { }

	private void Awake() { }

	public void Clear() { }

	public void OnScroll(float 丟不丏丐三丈丏不业) { }

	public void OnSelect(bool 不业业丏不丅下丌七) { }

	protected void 丄丗丒万一东丑世丅() { }

	protected void 世丈丟万丗丂丁世丒(string 丘业丑丕丕丅丙与不, bool 丑丆业一且丄丙业下) { }

}
