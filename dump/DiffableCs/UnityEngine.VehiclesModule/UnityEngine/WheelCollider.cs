namespace UnityEngine;

[NativeHeader("Modules/Vehicles/WheelCollider.h")]
[NativeHeader("PhysicsScriptingClasses.h")]
public class WheelCollider : Collider
{

	public float brakeTorque
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public Vector3 center
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public float forceAppPointDistance
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public WheelFrictionCurve forwardFriction
	{
		 get { } //Length: 147
		 set { } //Length: 133
	}

	public bool isGrounded
	{
		[NativeName("IsGrounded")]
		 get { } //Length: 118
	}

	internal bool isSupported
	{
		internal get { } //Length: 118
	}

	public float mass
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float motorTorque
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float radius
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float rotationSpeed
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float rpm
	{
		 get { } //Length: 118
	}

	public WheelFrictionCurve sidewaysFriction
	{
		 get { } //Length: 147
		 set { } //Length: 133
	}

	public float sprungMass
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float steerAngle
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float suspensionDistance
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public bool suspensionExpansionLimited
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public JointSpring suspensionSpring
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public float wheelDampingRate
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public WheelCollider() { }

	public void ConfigureVehicleSubsteps(float speedThreshold, int stepsBelowThreshold, int stepsAboveThreshold) { }

	private static void ConfigureVehicleSubsteps_Injected(IntPtr _unity_self, float speedThreshold, int stepsBelowThreshold, int stepsAboveThreshold) { }

	public float get_brakeTorque() { }

	private static float get_brakeTorque_Injected(IntPtr _unity_self) { }

	public Vector3 get_center() { }

	private static void get_center_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public float get_forceAppPointDistance() { }

	private static float get_forceAppPointDistance_Injected(IntPtr _unity_self) { }

	public WheelFrictionCurve get_forwardFriction() { }

	private static void get_forwardFriction_Injected(IntPtr _unity_self, out WheelFrictionCurve ret) { }

	[NativeName("IsGrounded")]
	public bool get_isGrounded() { }

	private static bool get_isGrounded_Injected(IntPtr _unity_self) { }

	internal bool get_isSupported() { }

	private static bool get_isSupported_Injected(IntPtr _unity_self) { }

	public float get_mass() { }

	private static float get_mass_Injected(IntPtr _unity_self) { }

	public float get_motorTorque() { }

	private static float get_motorTorque_Injected(IntPtr _unity_self) { }

	public float get_radius() { }

	private static float get_radius_Injected(IntPtr _unity_self) { }

	public float get_rotationSpeed() { }

	private static float get_rotationSpeed_Injected(IntPtr _unity_self) { }

	public float get_rpm() { }

	private static float get_rpm_Injected(IntPtr _unity_self) { }

	public WheelFrictionCurve get_sidewaysFriction() { }

	private static void get_sidewaysFriction_Injected(IntPtr _unity_self, out WheelFrictionCurve ret) { }

	public float get_sprungMass() { }

	private static float get_sprungMass_Injected(IntPtr _unity_self) { }

	public float get_steerAngle() { }

	private static float get_steerAngle_Injected(IntPtr _unity_self) { }

	public float get_suspensionDistance() { }

	private static float get_suspensionDistance_Injected(IntPtr _unity_self) { }

	public bool get_suspensionExpansionLimited() { }

	private static bool get_suspensionExpansionLimited_Injected(IntPtr _unity_self) { }

	public JointSpring get_suspensionSpring() { }

	private static void get_suspensionSpring_Injected(IntPtr _unity_self, out JointSpring ret) { }

	public float get_wheelDampingRate() { }

	private static float get_wheelDampingRate_Injected(IntPtr _unity_self) { }

	public bool GetGroundHit(out WheelHit hit) { }

	private static bool GetGroundHit_Injected(IntPtr _unity_self, out WheelHit hit) { }

	public void GetWorldPose(out Vector3 pos, out Quaternion quat) { }

	private static void GetWorldPose_Injected(IntPtr _unity_self, out Vector3 pos, out Quaternion quat) { }

	public void ResetSprungMasses() { }

	private static void ResetSprungMasses_Injected(IntPtr _unity_self) { }

	public void set_brakeTorque(float value) { }

	private static void set_brakeTorque_Injected(IntPtr _unity_self, float value) { }

	public void set_center(Vector3 value) { }

	private static void set_center_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_forceAppPointDistance(float value) { }

	private static void set_forceAppPointDistance_Injected(IntPtr _unity_self, float value) { }

	public void set_forwardFriction(WheelFrictionCurve value) { }

	private static void set_forwardFriction_Injected(IntPtr _unity_self, in WheelFrictionCurve value) { }

	public void set_mass(float value) { }

	private static void set_mass_Injected(IntPtr _unity_self, float value) { }

	public void set_motorTorque(float value) { }

	private static void set_motorTorque_Injected(IntPtr _unity_self, float value) { }

	public void set_radius(float value) { }

	private static void set_radius_Injected(IntPtr _unity_self, float value) { }

	public void set_rotationSpeed(float value) { }

	private static void set_rotationSpeed_Injected(IntPtr _unity_self, float value) { }

	public void set_sidewaysFriction(WheelFrictionCurve value) { }

	private static void set_sidewaysFriction_Injected(IntPtr _unity_self, in WheelFrictionCurve value) { }

	public void set_sprungMass(float value) { }

	private static void set_sprungMass_Injected(IntPtr _unity_self, float value) { }

	public void set_steerAngle(float value) { }

	private static void set_steerAngle_Injected(IntPtr _unity_self, float value) { }

	public void set_suspensionDistance(float value) { }

	private static void set_suspensionDistance_Injected(IntPtr _unity_self, float value) { }

	public void set_suspensionExpansionLimited(bool value) { }

	private static void set_suspensionExpansionLimited_Injected(IntPtr _unity_self, bool value) { }

	public void set_suspensionSpring(JointSpring value) { }

	private static void set_suspensionSpring_Injected(IntPtr _unity_self, in JointSpring value) { }

	public void set_wheelDampingRate(float value) { }

	private static void set_wheelDampingRate_Injected(IntPtr _unity_self, float value) { }

}
