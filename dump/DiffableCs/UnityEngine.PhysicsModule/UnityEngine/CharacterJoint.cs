namespace UnityEngine;

[NativeClass("Unity::CharacterJoint")]
[NativeHeader("Modules/Physics/CharacterJoint.h")]
[RequireComponent(typeof(Rigidbody))]
public class CharacterJoint : Joint
{

	public bool enableProjection
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public SoftJointLimit highTwistLimit
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public SoftJointLimit lowTwistLimit
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public float projectionAngle
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float projectionDistance
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public SoftJointLimit swing1Limit
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public SoftJointLimit swing2Limit
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public Vector3 swingAxis
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public SoftJointLimitSpring swingLimitSpring
	{
		 get { } //Length: 135
		 set { } //Length: 128
	}

	public SoftJointLimitSpring twistLimitSpring
	{
		 get { } //Length: 135
		 set { } //Length: 128
	}

	public CharacterJoint() { }

	public bool get_enableProjection() { }

	private static bool get_enableProjection_Injected(IntPtr _unity_self) { }

	public SoftJointLimit get_highTwistLimit() { }

	private static void get_highTwistLimit_Injected(IntPtr _unity_self, out SoftJointLimit ret) { }

	public SoftJointLimit get_lowTwistLimit() { }

	private static void get_lowTwistLimit_Injected(IntPtr _unity_self, out SoftJointLimit ret) { }

	public float get_projectionAngle() { }

	private static float get_projectionAngle_Injected(IntPtr _unity_self) { }

	public float get_projectionDistance() { }

	private static float get_projectionDistance_Injected(IntPtr _unity_self) { }

	public SoftJointLimit get_swing1Limit() { }

	private static void get_swing1Limit_Injected(IntPtr _unity_self, out SoftJointLimit ret) { }

	public SoftJointLimit get_swing2Limit() { }

	private static void get_swing2Limit_Injected(IntPtr _unity_self, out SoftJointLimit ret) { }

	public Vector3 get_swingAxis() { }

	private static void get_swingAxis_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public SoftJointLimitSpring get_swingLimitSpring() { }

	private static void get_swingLimitSpring_Injected(IntPtr _unity_self, out SoftJointLimitSpring ret) { }

	public SoftJointLimitSpring get_twistLimitSpring() { }

	private static void get_twistLimitSpring_Injected(IntPtr _unity_self, out SoftJointLimitSpring ret) { }

	public void set_enableProjection(bool value) { }

	private static void set_enableProjection_Injected(IntPtr _unity_self, bool value) { }

	public void set_highTwistLimit(SoftJointLimit value) { }

	private static void set_highTwistLimit_Injected(IntPtr _unity_self, in SoftJointLimit value) { }

	public void set_lowTwistLimit(SoftJointLimit value) { }

	private static void set_lowTwistLimit_Injected(IntPtr _unity_self, in SoftJointLimit value) { }

	public void set_projectionAngle(float value) { }

	private static void set_projectionAngle_Injected(IntPtr _unity_self, float value) { }

	public void set_projectionDistance(float value) { }

	private static void set_projectionDistance_Injected(IntPtr _unity_self, float value) { }

	public void set_swing1Limit(SoftJointLimit value) { }

	private static void set_swing1Limit_Injected(IntPtr _unity_self, in SoftJointLimit value) { }

	public void set_swing2Limit(SoftJointLimit value) { }

	private static void set_swing2Limit_Injected(IntPtr _unity_self, in SoftJointLimit value) { }

	public void set_swingAxis(Vector3 value) { }

	private static void set_swingAxis_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_swingLimitSpring(SoftJointLimitSpring value) { }

	private static void set_swingLimitSpring_Injected(IntPtr _unity_self, in SoftJointLimitSpring value) { }

	public void set_twistLimitSpring(SoftJointLimitSpring value) { }

	private static void set_twistLimitSpring_Injected(IntPtr _unity_self, in SoftJointLimitSpring value) { }

}
