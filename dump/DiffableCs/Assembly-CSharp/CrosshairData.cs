//Type is in global namespace

public class CrosshairData
{
	internal class aimSprite
	{
		public Vector2 offset; //Field offset: 0x10
		public string spriteName; //Field offset: 0x18
		public Vector2 spriteSize; //Field offset: 0x20

		public aimSprite(string 丐下丄丆丏世丁一一, Vector2 丅丐万下丙丂丁丆业, Vector2 丝不丗丙丏丌万丌丂) { }

	}

	public aimSprite center; //Field offset: 0x10
	public aimSprite down; //Field offset: 0x18
	public int ID; //Field offset: 0x20
	public aimSprite left; //Field offset: 0x28
	public aimSprite leftDown; //Field offset: 0x30
	public aimSprite leftUp; //Field offset: 0x38
	public string Name; //Field offset: 0x40
	public Texture2D PreviewTexture; //Field offset: 0x48
	public aimSprite up; //Field offset: 0x50

	public CrosshairData() { }

}
