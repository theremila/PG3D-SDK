namespace UsingTheirs.RemoteInspector;

public class Texture2DArrayRef : ObjectRef
{
	public TextureFormat format; //Field offset: 0x20
	public int width; //Field offset: 0x24
	public int height; //Field offset: 0x28
	public int depth; //Field offset: 0x2C

	public Texture2DArrayRef() { }

}
