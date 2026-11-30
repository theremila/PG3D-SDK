namespace Edelweiss.DecalSystem;

public class UVRectangle
{
	public string name; //Field offset: 0x10
	public Vector2 lowerLeftUV; //Field offset: 0x18
	public Vector2 upperRightUV; //Field offset: 0x20

	public Vector2 Size
	{
		 get { } //Length: 142
	}

	public UVRectangle() { }

	public Vector2 get_Size() { }

	public virtual string ToString() { }

}
