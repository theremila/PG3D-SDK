namespace Holoville.HOTween.Plugins.Core;

public abstract class ABSTweenPlugin
{
	protected object _startVal; //Field offset: 0x10
	protected object _endVal; //Field offset: 0x18
	protected float _duration; //Field offset: 0x20
	private bool _initialized; //Field offset: 0x24
	private bool _easeReversed; //Field offset: 0x25
	protected string _propName; //Field offset: 0x28
	internal Type targetType; //Field offset: 0x30
	protected EaseFunc ease; //Field offset: 0x38
	protected bool isRelative; //Field offset: 0x40
	protected bool ignoreAccessor; //Field offset: 0x41
	private EaseType easeType; //Field offset: 0x44
	private EaseInfo easeInfo; //Field offset: 0x48
	private EaseCurve easeCurve; //Field offset: 0x50
	internal bool wasStarted; //Field offset: 0x58
	private bool speedBasedDurationWasSet; //Field offset: 0x59
	private int prevCompletedLoops; //Field offset: 0x5C
	private bool _useSpeedTransformAccessors; //Field offset: 0x60
	private Transform _transformTarget; //Field offset: 0x68
	private HOAction<Vector3> _setTransformVector3; //Field offset: 0x70
	private HOFunc<Vector3> _getTransformVector3; //Field offset: 0x78
	private HOAction<Quaternion> _setTransformQuaternion; //Field offset: 0x80
	private HOFunc<Quaternion> _getTransformQuaternion; //Field offset: 0x88
	internal PropertyInfo propInfo; //Field offset: 0x90
	internal FieldInfo fieldInfo; //Field offset: 0x98
	protected Tweener tweenObj; //Field offset: 0xA0

	internal float duration
	{
		internal get { } //Length: 6
	}

	internal bool easeReversed
	{
		internal get { } //Length: 5
	}

	protected abstract object endVal
	{
		 set { } //Length: 0
	}

	internal bool initialized
	{
		internal get { } //Length: 5
	}

	internal override int pluginId
	{
		internal get { } //Length: 6
	}

	internal string propName
	{
		internal get { } //Length: 5
	}

	protected abstract object startVal
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	protected ABSTweenPlugin(object p_endVal, bool p_isRelative) { }

	[CompilerGenerated]
	private void <Init>b__0(Vector3 value) { }

	[CompilerGenerated]
	private Vector3 <Init>b__1() { }

	[CompilerGenerated]
	private void <Init>b__2(Vector3 value) { }

	[CompilerGenerated]
	private Vector3 <Init>b__3() { }

	[CompilerGenerated]
	private void <Init>b__4(Vector3 value) { }

	[CompilerGenerated]
	private Vector3 <Init>b__5() { }

	[CompilerGenerated]
	private void <Init>b__6(Quaternion value) { }

	[CompilerGenerated]
	private Quaternion <Init>b__7() { }

	[CompilerGenerated]
	private void <Init>b__8(Quaternion value) { }

	[CompilerGenerated]
	private Quaternion <Init>b__9() { }

	internal ABSTweenPlugin CloneBasic() { }

	internal override void Complete() { }

	protected abstract void DoUpdate(float p_totElapsed) { }

	internal void ForceSetIncremental(int p_diffIncr) { }

	internal void ForceSetSpeedBasedDuration() { }

	internal float get_duration() { }

	internal bool get_easeReversed() { }

	internal bool get_initialized() { }

	internal override int get_pluginId() { }

	internal string get_propName() { }

	protected abstract object get_startVal() { }

	protected abstract float GetSpeedBasedDuration(float p_speed) { }

	protected override object GetValue() { }

	internal override void Init(Tweener p_tweenObj, string p_propertyName, EaseType p_easeType, Type p_targetType, PropertyInfo p_propertyInfo, FieldInfo p_fieldInfo) { }

	internal void ReverseEase() { }

	internal override void Rewind() { }

	protected abstract void set_endVal(object value) { }

	protected abstract void set_startVal(object value) { }

	protected abstract void SetChangeVal() { }

	internal void SetEase(EaseType p_easeType) { }

	protected abstract void SetIncremental(int p_diffIncr) { }

	protected override void SetValue(object p_value) { }

	internal void Startup(bool p_onlyCalcSpeedBasedDur) { }

	internal void Startup() { }

	internal void Update(float p_totElapsed) { }

	internal override bool ValidateTarget(object p_target) { }

}
