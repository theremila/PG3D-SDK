namespace Holoville.HOTween.Plugins;

public class PlugVector3Path : ABSTweenPlugin
{
	private enum OrientType : int
	{
		None = 0,
		ToPath = 1,
		LookAtTransform = 2,
		LookAtPosition = 3,
	}

	private const int SUBDIVISIONS_MULTIPLIER; //Field offset: 0x0
	private const float EPSILON; //Field offset: 0x0
	private const float MIN_LOOKAHEAD; //Field offset: 0x0
	private const float MAX_LOOKAHED; //Field offset: 0x0
	internal static Type[] validPropTypes; //Field offset: 0x0
	internal static Type[] validValueTypes; //Field offset: 0x8
	internal Path path; //Field offset: 0xA8
	internal float pathPerc; //Field offset: 0xB0
	internal bool hasAdditionalStartingP; //Field offset: 0xB4
	private Vector3 typedStartVal; //Field offset: 0xB8
	private Vector3[] points; //Field offset: 0xC8
	private Vector3 diffChangeVal; //Field offset: 0xD0
	internal bool isClosedPath; //Field offset: 0xDC
	private OrientType orientType; //Field offset: 0xE0
	private float lookAheadVal; //Field offset: 0xE4
	private Axis lockPositionAxis; //Field offset: 0xE8
	private Axis lockRotationAxis; //Field offset: 0xEC
	private bool isPartialPath; //Field offset: 0xF0
	private bool usesLocalPosition; //Field offset: 0xF1
	private float startPerc; //Field offset: 0xF4
	private float changePerc; //Field offset: 0xF8
	private Vector3 lookPos; //Field offset: 0xFC
	private Transform lookTrans; //Field offset: 0x108
	private Transform orientTrans; //Field offset: 0x110
	[CompilerGenerated]
	private PathType <pathType>k__BackingField; //Field offset: 0x118

	protected virtual object endVal
	{
		 set { } //Length: 371
	}

	internal PathType pathType
	{
		[CompilerGenerated]
		internal get { } //Length: 7
	}

	protected virtual object startVal
	{
		 get { } //Length: 5
		 set { } //Length: 381
	}

	private static PlugVector3Path() { }

	internal virtual void Complete() { }

	protected virtual void DoUpdate(float p_totElapsed) { }

	[CompilerGenerated]
	internal PathType get_pathType() { }

	protected virtual object get_startVal() { }

	internal Vector3 GetConstPointOnPath(float t, bool p_updatePathPerc, Path p_path, out int out_waypointIndex) { }

	protected virtual float GetSpeedBasedDuration(float p_speed) { }

	internal virtual void Init(Tweener p_tweenObj, string p_propertyName, EaseType p_easeType, Type p_targetType, PropertyInfo p_propertyInfo, FieldInfo p_fieldInfo) { }

	internal virtual void Rewind() { }

	protected virtual void set_endVal(object value) { }

	protected virtual void set_startVal(object value) { }

	protected virtual void SetChangeVal() { }

	protected virtual void SetIncremental(int p_diffIncr) { }

}
