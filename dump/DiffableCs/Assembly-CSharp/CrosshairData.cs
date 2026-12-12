//Type is in global namespace

public class CrosshairData
{
	internal class aimSprite
	{
		public Vector2 offset; //Field offset: 0x10
		public string spriteName; //Field offset: 0x18
		public Vector2 spriteSize; //Field offset: 0x20

		public aimSprite(string 丞七专万丞丐一三丒, Vector2 世丞丞一丒不业丁丟, Vector2 丌丅与丙丈三丟不三) { }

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
