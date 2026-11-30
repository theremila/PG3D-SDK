//Type is in global namespace

public abstract class AbstractMessageItem : MonoBehaviour
{
	public bool isRead; //Field offset: 0x20
	public string timeStamp; //Field offset: 0x28
	protected UIPanel 丐东且丙东与世丆东; //Field offset: 0x30
	protected Transform 上万业丄业丝万丐丈; //Field offset: 0x38
	public int myWrapIndex; //Field offset: 0x40

	protected AbstractMessageItem() { }

	public abstract void SetBackground(丞一丈丄专与丘且不 丗丏且上七丑丂丒专) { }

	public abstract void SetFon(bool 丌丐上丟三丐丛丕丛) { }

	public abstract void SetWidth(int 丘丒下丛丒丂丅丄丐) { }

}
