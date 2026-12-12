//Type is in global namespace

public abstract class IMobeSettings : MonoBehaviour
{
	public float speedWalk; //Field offset: 0x20
	public float speedChasing; //Field offset: 0x24
	public float health; //Field offset: 0x28
	public float agroZone; //Field offset: 0x2C
	public float splash; //Field offset: 0x30
	public Vector3 scale; //Field offset: 0x34
	protected float 丛专专丐万丂丏丑与; //Field offset: 0x40

	protected IMobeSettings() { }

	internal abstract bool 丅世与丈丛且丆丙丛() { }

	internal void 丈业丏丐丆不不且与(float 丄与且丄丙丆业丅丁) { }

	internal abstract float 丕丝万丙丈丘丞丏丈(Object[] 丏丏丄世丂东专丘世) { }

	internal abstract void 丝丞丄下丝且丞丙丒(string 丞七专万丞丐一三丒) { }

}
