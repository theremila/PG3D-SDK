namespace UnityEngine;

[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystemForceField.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystemForceFieldManager.h")]
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
[NativeHeader("ParticleSystemScriptingClasses.h")]
[RequireComponent(typeof(Transform))]
public class ParticleSystemForceField : Behaviour
{

	public MinMaxCurve directionX
	{
		 get { } //Length: 207
		 set { } //Length: 347
	}

	[NativeName("DirectionX")]
	private MinMaxCurveBlittable directionXBlittable
	{
		private get { } //Length: 146
		private set { } //Length: 133
	}

	public MinMaxCurve directionY
	{
		 get { } //Length: 207
		 set { } //Length: 347
	}

	[NativeName("DirectionY")]
	private MinMaxCurveBlittable directionYBlittable
	{
		private get { } //Length: 146
		private set { } //Length: 133
	}

	public MinMaxCurve directionZ
	{
		 get { } //Length: 207
		 set { } //Length: 347
	}

	[NativeName("DirectionZ")]
	private MinMaxCurveBlittable directionZBlittable
	{
		private get { } //Length: 146
		private set { } //Length: 133
	}

	public MinMaxCurve drag
	{
		 get { } //Length: 207
		 set { } //Length: 347
	}

	[NativeName("Drag")]
	private MinMaxCurveBlittable dragBlittable
	{
		private get { } //Length: 146
		private set { } //Length: 133
	}

	public float endRange
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public MinMaxCurve gravity
	{
		 get { } //Length: 207
		 set { } //Length: 347
	}

	[NativeName("Gravity")]
	private MinMaxCurveBlittable gravityBlittable
	{
		private get { } //Length: 146
		private set { } //Length: 133
	}

	public float gravityFocus
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float length
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public bool multiplyDragByParticleSize
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public bool multiplyDragByParticleVelocity
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public MinMaxCurve rotationAttraction
	{
		 get { } //Length: 207
		 set { } //Length: 347
	}

	[NativeName("RotationAttraction")]
	private MinMaxCurveBlittable rotationAttractionBlittable
	{
		private get { } //Length: 146
		private set { } //Length: 133
	}

	public Vector2 rotationRandomness
	{
		 get { } //Length: 135
		 set { } //Length: 128
	}

	public MinMaxCurve rotationSpeed
	{
		 get { } //Length: 207
		 set { } //Length: 347
	}

	[NativeName("RotationSpeed")]
	private MinMaxCurveBlittable rotationSpeedBlittable
	{
		private get { } //Length: 146
		private set { } //Length: 133
	}

	[NativeName("ForceShape")]
	public ParticleSystemForceFieldShape shape
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public float startRange
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public Texture3D vectorField
	{
		 get { } //Length: 144
		 set { } //Length: 186
	}

	public MinMaxCurve vectorFieldAttraction
	{
		 get { } //Length: 207
		 set { } //Length: 347
	}

	[NativeName("VectorFieldAttraction")]
	private MinMaxCurveBlittable vectorFieldAttractionBlittable
	{
		private get { } //Length: 146
		private set { } //Length: 133
	}

	public MinMaxCurve vectorFieldSpeed
	{
		 get { } //Length: 207
		 set { } //Length: 347
	}

	[NativeName("VectorFieldSpeed")]
	private MinMaxCurveBlittable vectorFieldSpeedBlittable
	{
		private get { } //Length: 146
		private set { } //Length: 133
	}

	public ParticleSystemForceField() { }

	public MinMaxCurve get_directionX() { }

	private MinMaxCurveBlittable get_directionXBlittable() { }

	private static void get_directionXBlittable_Injected(IntPtr _unity_self, out MinMaxCurveBlittable ret) { }

	public MinMaxCurve get_directionY() { }

	private MinMaxCurveBlittable get_directionYBlittable() { }

	private static void get_directionYBlittable_Injected(IntPtr _unity_self, out MinMaxCurveBlittable ret) { }

	public MinMaxCurve get_directionZ() { }

	private MinMaxCurveBlittable get_directionZBlittable() { }

	private static void get_directionZBlittable_Injected(IntPtr _unity_self, out MinMaxCurveBlittable ret) { }

	public MinMaxCurve get_drag() { }

	private MinMaxCurveBlittable get_dragBlittable() { }

	private static void get_dragBlittable_Injected(IntPtr _unity_self, out MinMaxCurveBlittable ret) { }

	public float get_endRange() { }

	private static float get_endRange_Injected(IntPtr _unity_self) { }

	public MinMaxCurve get_gravity() { }

	private MinMaxCurveBlittable get_gravityBlittable() { }

	private static void get_gravityBlittable_Injected(IntPtr _unity_self, out MinMaxCurveBlittable ret) { }

	public float get_gravityFocus() { }

	private static float get_gravityFocus_Injected(IntPtr _unity_self) { }

	public float get_length() { }

	private static float get_length_Injected(IntPtr _unity_self) { }

	public bool get_multiplyDragByParticleSize() { }

	private static bool get_multiplyDragByParticleSize_Injected(IntPtr _unity_self) { }

	public bool get_multiplyDragByParticleVelocity() { }

	private static bool get_multiplyDragByParticleVelocity_Injected(IntPtr _unity_self) { }

	public MinMaxCurve get_rotationAttraction() { }

	private MinMaxCurveBlittable get_rotationAttractionBlittable() { }

	private static void get_rotationAttractionBlittable_Injected(IntPtr _unity_self, out MinMaxCurveBlittable ret) { }

	public Vector2 get_rotationRandomness() { }

	private static void get_rotationRandomness_Injected(IntPtr _unity_self, out Vector2 ret) { }

	public MinMaxCurve get_rotationSpeed() { }

	private MinMaxCurveBlittable get_rotationSpeedBlittable() { }

	private static void get_rotationSpeedBlittable_Injected(IntPtr _unity_self, out MinMaxCurveBlittable ret) { }

	public ParticleSystemForceFieldShape get_shape() { }

	private static ParticleSystemForceFieldShape get_shape_Injected(IntPtr _unity_self) { }

	public float get_startRange() { }

	private static float get_startRange_Injected(IntPtr _unity_self) { }

	public Texture3D get_vectorField() { }

	private static IntPtr get_vectorField_Injected(IntPtr _unity_self) { }

	public MinMaxCurve get_vectorFieldAttraction() { }

	private MinMaxCurveBlittable get_vectorFieldAttractionBlittable() { }

	private static void get_vectorFieldAttractionBlittable_Injected(IntPtr _unity_self, out MinMaxCurveBlittable ret) { }

	public MinMaxCurve get_vectorFieldSpeed() { }

	private MinMaxCurveBlittable get_vectorFieldSpeedBlittable() { }

	private static void get_vectorFieldSpeedBlittable_Injected(IntPtr _unity_self, out MinMaxCurveBlittable ret) { }

	public void set_directionX(MinMaxCurve value) { }

	private void set_directionXBlittable(MinMaxCurveBlittable value) { }

	private static void set_directionXBlittable_Injected(IntPtr _unity_self, in MinMaxCurveBlittable value) { }

	public void set_directionY(MinMaxCurve value) { }

	private void set_directionYBlittable(MinMaxCurveBlittable value) { }

	private static void set_directionYBlittable_Injected(IntPtr _unity_self, in MinMaxCurveBlittable value) { }

	public void set_directionZ(MinMaxCurve value) { }

	private void set_directionZBlittable(MinMaxCurveBlittable value) { }

	private static void set_directionZBlittable_Injected(IntPtr _unity_self, in MinMaxCurveBlittable value) { }

	public void set_drag(MinMaxCurve value) { }

	private void set_dragBlittable(MinMaxCurveBlittable value) { }

	private static void set_dragBlittable_Injected(IntPtr _unity_self, in MinMaxCurveBlittable value) { }

	public void set_endRange(float value) { }

	private static void set_endRange_Injected(IntPtr _unity_self, float value) { }

	public void set_gravity(MinMaxCurve value) { }

	private void set_gravityBlittable(MinMaxCurveBlittable value) { }

	private static void set_gravityBlittable_Injected(IntPtr _unity_self, in MinMaxCurveBlittable value) { }

	public void set_gravityFocus(float value) { }

	private static void set_gravityFocus_Injected(IntPtr _unity_self, float value) { }

	public void set_length(float value) { }

	private static void set_length_Injected(IntPtr _unity_self, float value) { }

	public void set_multiplyDragByParticleSize(bool value) { }

	private static void set_multiplyDragByParticleSize_Injected(IntPtr _unity_self, bool value) { }

	public void set_multiplyDragByParticleVelocity(bool value) { }

	private static void set_multiplyDragByParticleVelocity_Injected(IntPtr _unity_self, bool value) { }

	public void set_rotationAttraction(MinMaxCurve value) { }

	private void set_rotationAttractionBlittable(MinMaxCurveBlittable value) { }

	private static void set_rotationAttractionBlittable_Injected(IntPtr _unity_self, in MinMaxCurveBlittable value) { }

	public void set_rotationRandomness(Vector2 value) { }

	private static void set_rotationRandomness_Injected(IntPtr _unity_self, in Vector2 value) { }

	public void set_rotationSpeed(MinMaxCurve value) { }

	private void set_rotationSpeedBlittable(MinMaxCurveBlittable value) { }

	private static void set_rotationSpeedBlittable_Injected(IntPtr _unity_self, in MinMaxCurveBlittable value) { }

	public void set_shape(ParticleSystemForceFieldShape value) { }

	private static void set_shape_Injected(IntPtr _unity_self, ParticleSystemForceFieldShape value) { }

	public void set_startRange(float value) { }

	private static void set_startRange_Injected(IntPtr _unity_self, float value) { }

	public void set_vectorField(Texture3D value) { }

	private static void set_vectorField_Injected(IntPtr _unity_self, IntPtr value) { }

	public void set_vectorFieldAttraction(MinMaxCurve value) { }

	private void set_vectorFieldAttractionBlittable(MinMaxCurveBlittable value) { }

	private static void set_vectorFieldAttractionBlittable_Injected(IntPtr _unity_self, in MinMaxCurveBlittable value) { }

	public void set_vectorFieldSpeed(MinMaxCurve value) { }

	private void set_vectorFieldSpeedBlittable(MinMaxCurveBlittable value) { }

	private static void set_vectorFieldSpeedBlittable_Injected(IntPtr _unity_self, in MinMaxCurveBlittable value) { }

}
