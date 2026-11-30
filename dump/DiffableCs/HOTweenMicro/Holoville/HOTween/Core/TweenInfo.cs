namespace Holoville.HOTween.Core;

public class TweenInfo
{
	public ABSTweenComponent tween; //Field offset: 0x10
	public bool isSequence; //Field offset: 0x18
	public List<Object> targets; //Field offset: 0x20

	public TweenInfo(ABSTweenComponent tween) { }

}
