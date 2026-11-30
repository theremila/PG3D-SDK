namespace Holoville.HOTween.Plugins.Core;

public class PlugColor : ABSTweenPlugin
{
	internal static Type[] validPropTypes; //Field offset: 0x0
	internal static Type[] validValueTypes; //Field offset: 0x8
	private Color typedStartVal; //Field offset: 0xA8
	private Color typedEndVal; //Field offset: 0xB8
	private Color diffChangeVal; //Field offset: 0xC8

	protected virtual object endVal
	{
		 set { } //Length: 150
	}

	protected virtual object startVal
	{
		 get { } //Length: 5
		 set { } //Length: 409
	}

	private static PlugColor() { }

	public PlugColor(Color p_endVal, bool p_isRelative) { }

	protected virtual void DoUpdate(float p_totElapsed) { }

	protected virtual object get_startVal() { }

	protected virtual float GetSpeedBasedDuration(float p_speed) { }

	protected virtual void set_endVal(object value) { }

	protected virtual void set_startVal(object value) { }

	protected virtual void SetChangeVal() { }

	protected virtual void SetIncremental(int p_diffIncr) { }

}
