namespace Holoville.HOTween.Core;

internal class OverwriteManager
{
	internal bool enabled; //Field offset: 0x10
	internal bool logWarnings; //Field offset: 0x11
	private readonly List<Tweener> runningTweens; //Field offset: 0x18

	public OverwriteManager() { }

	public void AddTween(Tweener p_tween) { }

	public void RemoveTween(Tweener p_tween) { }

}
