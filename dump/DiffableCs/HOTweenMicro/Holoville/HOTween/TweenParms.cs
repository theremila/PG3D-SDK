namespace Holoville.HOTween;

public class TweenParms : ABSTweenComponentParms
{
	private class HOTPropData
	{
		public readonly string propName; //Field offset: 0x10
		public readonly object endValOrPlugin; //Field offset: 0x18
		public readonly bool isRelative; //Field offset: 0x20

		public HOTPropData(string p_propName, object p_endValOrPlugin, bool p_isRelative) { }

	}

	private static readonly Dictionary<Type, String> _TypeToShortString; //Field offset: 0x0
	private bool pixelPerfect; //Field offset: 0x120
	private bool speedBased; //Field offset: 0x121
	private EaseType easeType; //Field offset: 0x124
	private AnimationCurve easeAnimCurve; //Field offset: 0x128
	private float easeOvershootOrAmplitude; //Field offset: 0x130
	private float easePeriod; //Field offset: 0x134
	private float delay; //Field offset: 0x138
	private List<HOTPropData> propDatas; //Field offset: 0x140
	private bool isFrom; //Field offset: 0x148
	private TweenCallback onPluginOverwritten; //Field offset: 0x150
	private TweenCallbackWParms onPluginOverwrittenWParms; //Field offset: 0x158
	private Object[] onPluginOverwrittenParms; //Field offset: 0x160

	private static TweenParms() { }

	public TweenParms() { }

	public TweenParms Ease(EaseType p_easeType) { }

	public TweenParms Ease(EaseType p_easeType, float p_amplitude, float p_period) { }

	internal void InitializeObject(Tweener p_tweenObj, object p_target) { }

	internal TweenParms IsFrom() { }

	public TweenParms Loops(int p_loops, LoopType p_loopType) { }

	public TweenParms OnComplete(TweenCallback p_function) { }

	public TweenParms OnStepComplete(TweenCallback p_function) { }

	public TweenParms OnUpdate(TweenCallback p_function) { }

	public TweenParms Prop(string p_propName, ABSTweenPlugin p_plugin) { }

	public TweenParms Prop(string p_propName, object p_endVal) { }

	public TweenParms Prop(string p_propName, object p_endVal, bool p_isRelative) { }

	public TweenParms UpdateType(UpdateType p_updateType) { }

	private static bool ValidateValue(object p_val, Type[] p_validVals) { }

}
