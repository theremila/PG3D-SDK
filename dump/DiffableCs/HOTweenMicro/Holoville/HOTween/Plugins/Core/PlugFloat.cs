namespace Holoville.HOTween.Plugins.Core;

public class PlugFloat : ABSTweenPlugin
{
	internal static Type[] validPropTypes; //Field offset: 0x0
	internal static Type[] validValueTypes; //Field offset: 0x8
	private float typedStartVal; //Field offset: 0xA8
	private float typedEndVal; //Field offset: 0xAC
	private float changeVal; //Field offset: 0xB0

	protected virtual object endVal
	{
		 set { } //Length: 133
	}

	protected virtual object startVal
	{
		 get { } //Length: 5
		 set { } //Length: 280
	}

	private static PlugFloat() { }

	public PlugFloat(float p_endVal, bool p_isRelative) { }

	protected virtual void DoUpdate(float p_totElapsed) { }

	protected virtual object get_startVal() { }

	protected virtual float GetSpeedBasedDuration(float p_speed) { }

	protected virtual void set_endVal(object value) { }

	protected virtual void set_startVal(object value) { }

	protected virtual void SetChangeVal() { }

	protected virtual void SetIncremental(int p_diffIncr) { }

}
