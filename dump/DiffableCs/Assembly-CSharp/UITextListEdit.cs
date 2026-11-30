//Type is in global namespace

[AddComponentMenu("NGUI/UI/Text List")]
public class UITextListEdit : MonoBehaviour
{
	internal class 一丂丆丂丗东丐丅丌
	{
		public String[] 丈丒世上丒丐上丛丂; //Field offset: 0x10
		public string 三上上丒东丘丝一丅; //Field offset: 0x18

		public 一丂丆丂丗东丐丅丌() { }

	}

	internal enum 丄不下丌丁世万下丂 : int
	{
		Text = 0,
		Chat = 1,
	}

	public int maxEntries; //Field offset: 0x20
	public float maxHeight; //Field offset: 0x24
	public float maxWidth; //Field offset: 0x28
	protected List<一丂丆丂丗东丐丅丌> 业万丆丆丐丒丂东世; //Field offset: 0x30
	protected float 丄七丄丏丟丛万丅丞; //Field offset: 0x38
	protected bool 丒专丌与业丛丗丈丕; //Field offset: 0x3C
	protected Char[] 三丟丛丏丛与三世下; //Field offset: 0x40
	protected int 丒丈丟一丆丙丆丏丄; //Field offset: 0x48
	public 丄不下丌丁世万下丂 style; //Field offset: 0x4C
	public bool supportScrollWheel; //Field offset: 0x50
	public UILabel textLabel; //Field offset: 0x58

	public UITextListEdit() { }

	public void Add(string 三上上丒东丘丝一丅) { }

	private void Awake() { }

	public void Clear() { }

	public void OnScroll(float 世丑业丄东丁世丙丕) { }

	public void OnSelect(bool 丑上七丁万丙不丈丟) { }

	protected void 下丆丅不业七丌丄且() { }

	protected void 丕东丞三丗丄丌丅专(string 三上上丒东丘丝一丅, bool 丒丛丑与丈丕万且丘) { }

}
