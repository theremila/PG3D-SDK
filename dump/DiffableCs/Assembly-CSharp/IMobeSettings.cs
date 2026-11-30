//Type is in global namespace

public abstract class IMobeSettings : MonoBehaviour
{
	public float speedWalk; //Field offset: 0x20
	public float speedChasing; //Field offset: 0x24
	public float health; //Field offset: 0x28
	public float agroZone; //Field offset: 0x2C
	public float splash; //Field offset: 0x30
	public Vector3 scale; //Field offset: 0x34
	protected float 丕丕丂且万业丄丟丁; //Field offset: 0x40

	protected IMobeSettings() { }

	internal void 丆不与丝与业丒丁丙(float 丁丝下丗上七与不丕) { }

	internal abstract bool 三丟丗丈丝上东丆丅() { }

	internal abstract float 东丂东丗丟丝丈与专(Object[] 一万丒下丑丕丗丙丙) { }

	internal abstract void 东不丞东丂不丄不丕(string 丐下丄丆丏世丁一一) { }

}
