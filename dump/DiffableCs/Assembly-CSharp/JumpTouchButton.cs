//Type is in global namespace

public class JumpTouchButton : TouchButton
{
	public GameObject jumpIcon; //Field offset: 0x88
	public GameObject jetPackIcon; //Field offset: 0x90
	public GameObject jumpOutIcon; //Field offset: 0x98
	public GameObject jumpOutTutorHint; //Field offset: 0xA0
	public GameObject gliderOn; //Field offset: 0xA8
	public GameObject gliderOff; //Field offset: 0xB0
	public GameObject blockedJump; //Field offset: 0xB8
	public GameObject circle; //Field offset: 0xC0
	public GameObject backGround; //Field offset: 0xC8
	private bool 丐下丕七丞丒丌业丒; //Field offset: 0xD0
	private float 丁丛丙丈丏万丁丁丞; //Field offset: 0xD4
	private float 丕不丈丙丝丕丁丒七; //Field offset: 0xD8
	private bool 丆丌丑丑丕丝丁丟世; //Field offset: 0xDC

	public JumpTouchButton() { }

	public virtual void ButtonUpdate() { }

	public virtual bool CanPress() { }

	public virtual bool IsActive() { }

	public virtual void SetPressed(bool 上丘东丕且不丝下万) { }

}
