//Type is in global namespace

public class NJGAtlas : MonoBehaviour
{
	internal class Sprite
	{
		public int id; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public Rect uvs; //Field offset: 0x20
		public bool initialized; //Field offset: 0x30
		private Vector2 mPos; //Field offset: 0x34
		private Vector2 mSize; //Field offset: 0x3C

		public float height
		{
			 get { } //Length: 69
		}

		public Vector2 position
		{
			 get { } //Length: 204
		}

		public Vector2 size
		{
			 get { } //Length: 257
		}

		public float width
		{
			 get { } //Length: 69
		}

		public Sprite() { }

		public float get_height() { }

		public Vector2 get_position() { }

		public Vector2 get_size() { }

		public float get_width() { }

	}

	public Shader shader; //Field offset: 0x20
	public int size; //Field offset: 0x28
	public int padding; //Field offset: 0x2C
	public Sprite[] sprites; //Field offset: 0x30
	public Texture2D texture; //Field offset: 0x38
	public Material spriteMaterial; //Field offset: 0x40
	private List<String> 七丈业丈丝丝丘丛下; //Field offset: 0x48

	public NJGAtlas() { }

	public void ChangeColor(Mesh 且上万丁丙丌丘且一, Color 下三东上丆三丘丟丈) { }

	public void ChangeSprite(Mesh 且上万丁丙丌丘且一, Rect 东丐一丈丏丆一丄不) { }

	public void CreateSprite(GameObject 上且不丌万丒丛一丆, Rect 东丐一丈丏丆一丄不, Color 下三东上丆三丘丟丈) { }

	public List<String> GetListOfSprites() { }

	public List<String> GetListOfSprites(string 丘丁丗世丐下丕丄一) { }

	public Sprite GetSprite(int 丟丝万丏丟丑丈丗业) { }

	public Sprite GetSprite(string 不丟丅上丒丄丛丐丆) { }

}
