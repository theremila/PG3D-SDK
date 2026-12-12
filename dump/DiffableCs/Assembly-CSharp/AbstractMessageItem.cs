//Type is in global namespace

public abstract class AbstractMessageItem : MonoBehaviour
{
	public bool isRead; //Field offset: 0x20
	public string timeStamp; //Field offset: 0x28
	protected UIPanel 且丁不丄万丛丙丌专; //Field offset: 0x30
	protected Transform 丙业丝业专丂且与一; //Field offset: 0x38
	public int myWrapIndex; //Field offset: 0x40

	protected AbstractMessageItem() { }

	public abstract void SetBackground(丁东与上丈七世上一 七丏与七丆丐丞丞下) { }

	public abstract void SetFon(bool 丘丌三丝丆丙一专丈) { }

	public abstract void SetWidth(int 丗丅不丝万丝丂丁上) { }

}
