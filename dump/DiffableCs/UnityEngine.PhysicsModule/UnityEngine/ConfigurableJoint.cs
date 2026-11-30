namespace UnityEngine;

[NativeClass("Unity::ConfigurableJoint")]
[NativeHeader("Modules/Physics/ConfigurableJoint.h")]
[RequireComponent(typeof(Rigidbody))]
public class ConfigurableJoint : Joint
{

	public JointDrive angularXDrive
	{
		 get { } //Length: 142
		 set { } //Length: 133
	}

	public SoftJointLimitSpring angularXLimitSpring
	{
		 get { } //Length: 135
		 set { } //Length: 128
	}

	public ConfigurableJointMotion angularXMotion
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public SoftJointLimit angularYLimit
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public ConfigurableJointMotion angularYMotion
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public JointDrive angularYZDrive
	{
		 get { } //Length: 142
		 set { } //Length: 133
	}

	public SoftJointLimitSpring angularYZLimitSpring
	{
		 get { } //Length: 135
		 set { } //Length: 128
	}

	public SoftJointLimit angularZLimit
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public ConfigurableJointMotion angularZMotion
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public bool configuredInWorldSpace
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public SoftJointLimit highAngularXLimit
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public SoftJointLimit linearLimit
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public SoftJointLimitSpring linearLimitSpring
	{
		 get { } //Length: 135
		 set { } //Length: 128
	}

	public SoftJointLimit lowAngularXLimit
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

	public JointProjectionMode projectionMode
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public RotationDriveMode rotationDriveMode
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public Vector3 secondaryAxis
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public JointDrive slerpDrive
	{
		 get { } //Length: 142
		 set { } //Length: 133
	}

	public bool swapBodies
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public Vector3 targetAngularVelocity
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public Vector3 targetPosition
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public Quaternion targetRotation
	{
		 get { } //Length: 142
		 set { } //Length: 133
	}

	public Vector3 targetVelocity
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public JointDrive xDrive
	{
		 get { } //Length: 142
		 set { } //Length: 133
	}

	public ConfigurableJointMotion xMotion
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public JointDrive yDrive
	{
		 get { } //Length: 142
		 set { } //Length: 133
	}

	public ConfigurableJointMotion yMotion
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public JointDrive zDrive
	{
		 get { } //Length: 142
		 set { } //Length: 133
	}

	public ConfigurableJointMotion zMotion
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public ConfigurableJoint() { }

	public JointDrive get_angularXDrive() { }

	private static void get_angularXDrive_Injected(IntPtr _unity_self, out JointDrive ret) { }

	public SoftJointLimitSpring get_angularXLimitSpring() { }

	private static void get_angularXLimitSpring_Injected(IntPtr _unity_self, out SoftJointLimitSpring ret) { }

	public ConfigurableJointMotion get_angularXMotion() { }

	private static ConfigurableJointMotion get_angularXMotion_Injected(IntPtr _unity_self) { }

	public SoftJointLimit get_angularYLimit() { }

	private static void get_angularYLimit_Injected(IntPtr _unity_self, out SoftJointLimit ret) { }

	public ConfigurableJointMotion get_angularYMotion() { }

	private static ConfigurableJointMotion get_angularYMotion_Injected(IntPtr _unity_self) { }

	public JointDrive get_angularYZDrive() { }

	private static void get_angularYZDrive_Injected(IntPtr _unity_self, out JointDrive ret) { }

	public SoftJointLimitSpring get_angularYZLimitSpring() { }

	private static void get_angularYZLimitSpring_Injected(IntPtr _unity_self, out SoftJointLimitSpring ret) { }

	public SoftJointLimit get_angularZLimit() { }

	private static void get_angularZLimit_Injected(IntPtr _unity_self, out SoftJointLimit ret) { }

	public ConfigurableJointMotion get_angularZMotion() { }

	private static ConfigurableJointMotion get_angularZMotion_Injected(IntPtr _unity_self) { }

	public bool get_configuredInWorldSpace() { }

	private static bool get_configuredInWorldSpace_Injected(IntPtr _unity_self) { }

	public SoftJointLimit get_highAngularXLimit() { }

	private static void get_highAngularXLimit_Injected(IntPtr _unity_self, out SoftJointLimit ret) { }

	public SoftJointLimit get_linearLimit() { }

	private static void get_linearLimit_Injected(IntPtr _unity_self, out SoftJointLimit ret) { }

	public SoftJointLimitSpring get_linearLimitSpring() { }

	private static void get_linearLimitSpring_Injected(IntPtr _unity_self, out SoftJointLimitSpring ret) { }

	public SoftJointLimit get_lowAngularXLimit() { }

	private static void get_lowAngularXLimit_Injected(IntPtr _unity_self, out SoftJointLimit ret) { }

	public float get_projectionAngle() { }

	private static float get_projectionAngle_Injected(IntPtr _unity_self) { }

	public float get_projectionDistance() { }

	private static float get_projectionDistance_Injected(IntPtr _unity_self) { }

	public JointProjectionMode get_projectionMode() { }

	private static JointProjectionMode get_projectionMode_Injected(IntPtr _unity_self) { }

	public RotationDriveMode get_rotationDriveMode() { }

	private static RotationDriveMode get_rotationDriveMode_Injected(IntPtr _unity_self) { }

	public Vector3 get_secondaryAxis() { }

	private static void get_secondaryAxis_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public JointDrive get_slerpDrive() { }

	private static void get_slerpDrive_Injected(IntPtr _unity_self, out JointDrive ret) { }

	public bool get_swapBodies() { }

	private static bool get_swapBodies_Injected(IntPtr _unity_self) { }

	public Vector3 get_targetAngularVelocity() { }

	private static void get_targetAngularVelocity_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public Vector3 get_targetPosition() { }

	private static void get_targetPosition_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public Quaternion get_targetRotation() { }

	private static void get_targetRotation_Injected(IntPtr _unity_self, out Quaternion ret) { }

	public Vector3 get_targetVelocity() { }

	private static void get_targetVelocity_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public JointDrive get_xDrive() { }

	private static void get_xDrive_Injected(IntPtr _unity_self, out JointDrive ret) { }

	public ConfigurableJointMotion get_xMotion() { }

	private static ConfigurableJointMotion get_xMotion_Injected(IntPtr _unity_self) { }

	public JointDrive get_yDrive() { }

	private static void get_yDrive_Injected(IntPtr _unity_self, out JointDrive ret) { }

	public ConfigurableJointMotion get_yMotion() { }

	private static ConfigurableJointMotion get_yMotion_Injected(IntPtr _unity_self) { }

	public JointDrive get_zDrive() { }

	private static void get_zDrive_Injected(IntPtr _unity_self, out JointDrive ret) { }

	public ConfigurableJointMotion get_zMotion() { }

	private static ConfigurableJointMotion get_zMotion_Injected(IntPtr _unity_self) { }

	public void set_angularXDrive(JointDrive value) { }

	private static void set_angularXDrive_Injected(IntPtr _unity_self, in JointDrive value) { }

	public void set_angularXLimitSpring(SoftJointLimitSpring value) { }

	private static void set_angularXLimitSpring_Injected(IntPtr _unity_self, in SoftJointLimitSpring value) { }

	public void set_angularXMotion(ConfigurableJointMotion value) { }

	private static void set_angularXMotion_Injected(IntPtr _unity_self, ConfigurableJointMotion value) { }

	public void set_angularYLimit(SoftJointLimit value) { }

	private static void set_angularYLimit_Injected(IntPtr _unity_self, in SoftJointLimit value) { }

	public void set_angularYMotion(ConfigurableJointMotion value) { }

	private static void set_angularYMotion_Injected(IntPtr _unity_self, ConfigurableJointMotion value) { }

	public void set_angularYZDrive(JointDrive value) { }

	private static void set_angularYZDrive_Injected(IntPtr _unity_self, in JointDrive value) { }

	public void set_angularYZLimitSpring(SoftJointLimitSpring value) { }

	private static void set_angularYZLimitSpring_Injected(IntPtr _unity_self, in SoftJointLimitSpring value) { }

	public void set_angularZLimit(SoftJointLimit value) { }

	private static void set_angularZLimit_Injected(IntPtr _unity_self, in SoftJointLimit value) { }

	public void set_angularZMotion(ConfigurableJointMotion value) { }

	private static void set_angularZMotion_Injected(IntPtr _unity_self, ConfigurableJointMotion value) { }

	public void set_configuredInWorldSpace(bool value) { }

	private static void set_configuredInWorldSpace_Injected(IntPtr _unity_self, bool value) { }

	public void set_highAngularXLimit(SoftJointLimit value) { }

	private static void set_highAngularXLimit_Injected(IntPtr _unity_self, in SoftJointLimit value) { }

	public void set_linearLimit(SoftJointLimit value) { }

	private static void set_linearLimit_Injected(IntPtr _unity_self, in SoftJointLimit value) { }

	public void set_linearLimitSpring(SoftJointLimitSpring value) { }

	private static void set_linearLimitSpring_Injected(IntPtr _unity_self, in SoftJointLimitSpring value) { }

	public void set_lowAngularXLimit(SoftJointLimit value) { }

	private static void set_lowAngularXLimit_Injected(IntPtr _unity_self, in SoftJointLimit value) { }

	public void set_projectionAngle(float value) { }

	private static void set_projectionAngle_Injected(IntPtr _unity_self, float value) { }

	public void set_projectionDistance(float value) { }

	private static void set_projectionDistance_Injected(IntPtr _unity_self, float value) { }

	public void set_projectionMode(JointProjectionMode value) { }

	private static void set_projectionMode_Injected(IntPtr _unity_self, JointProjectionMode value) { }

	public void set_rotationDriveMode(RotationDriveMode value) { }

	private static void set_rotationDriveMode_Injected(IntPtr _unity_self, RotationDriveMode value) { }

	public void set_secondaryAxis(Vector3 value) { }

	private static void set_secondaryAxis_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_slerpDrive(JointDrive value) { }

	private static void set_slerpDrive_Injected(IntPtr _unity_self, in JointDrive value) { }

	public void set_swapBodies(bool value) { }

	private static void set_swapBodies_Injected(IntPtr _unity_self, bool value) { }

	public void set_targetAngularVelocity(Vector3 value) { }

	private static void set_targetAngularVelocity_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_targetPosition(Vector3 value) { }

	private static void set_targetPosition_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_targetRotation(Quaternion value) { }

	private static void set_targetRotation_Injected(IntPtr _unity_self, in Quaternion value) { }

	public void set_targetVelocity(Vector3 value) { }

	private static void set_targetVelocity_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_xDrive(JointDrive value) { }

	private static void set_xDrive_Injected(IntPtr _unity_self, in JointDrive value) { }

	public void set_xMotion(ConfigurableJointMotion value) { }

	private static void set_xMotion_Injected(IntPtr _unity_self, ConfigurableJointMotion value) { }

	public void set_yDrive(JointDrive value) { }

	private static void set_yDrive_Injected(IntPtr _unity_self, in JointDrive value) { }

	public void set_yMotion(ConfigurableJointMotion value) { }

	private static void set_yMotion_Injected(IntPtr _unity_self, ConfigurableJointMotion value) { }

	public void set_zDrive(JointDrive value) { }

	private static void set_zDrive_Injected(IntPtr _unity_self, in JointDrive value) { }

	public void set_zMotion(ConfigurableJointMotion value) { }

	private static void set_zMotion_Injected(IntPtr _unity_self, ConfigurableJointMotion value) { }

}
