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
	private List<String> 丝万三与丟丂专丕与; //Field offset: 0x48

	public NJGAtlas() { }

	public void ChangeColor(Mesh 东万丄丐与下丈丅丁, Color 丘东专丑七丗丌业世) { }

	public void ChangeSprite(Mesh 东万丄丐与下丈丅丁, Rect 丝丄丌丞与丄且丅丆) { }

	public void CreateSprite(GameObject 丂丄丝丂业一丝丆丟, Rect 丝丄丌丞与丄且丅丆, Color 丘东专丑七丗丌业世) { }

	public List<String> GetListOfSprites() { }

	public List<String> GetListOfSprites(string 丁丒一丟三丒下丛专) { }

	public Sprite GetSprite(int 三丄丛丛丌丂三丂丏) { }

	public Sprite GetSprite(string 丕东丟专且丁丒丁丑) { }

}
