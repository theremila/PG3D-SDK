namespace Holoville.HOTween;

public class TweenEvent
{
	private readonly IHOTweenComponent _tween; //Field offset: 0x10
	private readonly Object[] _parms; //Field offset: 0x18
	private readonly ABSTweenPlugin _plugin; //Field offset: 0x20

	public Object[] parms
	{
		 get { } //Length: 5
	}

	internal TweenEvent(IHOTweenComponent p_tween, Object[] p_parms) { }

	internal TweenEvent(IHOTweenComponent p_tween, Object[] p_parms, ABSTweenPlugin p_plugin) { }

	public Object[] get_parms() { }

}
