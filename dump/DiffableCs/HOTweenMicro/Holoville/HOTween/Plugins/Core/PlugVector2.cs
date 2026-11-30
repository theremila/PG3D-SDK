namespace Holoville.HOTween.Plugins.Core;

public class PlugVector2 : ABSTweenPlugin
{
	internal static Type[] validPropTypes; //Field offset: 0x0
	internal static Type[] validValueTypes; //Field offset: 0x8
	private Vector2 typedStartVal; //Field offset: 0xA8
	private Vector2 typedEndVal; //Field offset: 0xB0
	private Vector2 changeVal; //Field offset: 0xB8

	protected virtual object endVal
	{
		 set { } //Length: 169
	}

	protected virtual object startVal
	{
		 get { } //Length: 5
		 set { } //Length: 381
	}

	private static PlugVector2() { }

	public PlugVector2(Vector2 p_endVal, bool p_isRelative) { }

	protected virtual void DoUpdate(float p_totElapsed) { }

	protected virtual object get_startVal() { }

	protected virtual float GetSpeedBasedDuration(float p_speed) { }

	protected virtual void set_endVal(object value) { }

	protected virtual void set_startVal(object value) { }

	protected virtual void SetChangeVal() { }

	protected virtual void SetIncremental(int p_diffIncr) { }

}
