namespace UnityEngine;

[NativeHeader("Modules/Physics/CharacterController.h")]
public class CharacterController : Collider
{

	public Vector3 center
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public CollisionFlags collisionFlags
	{
		 get { } //Length: 118
	}

	public bool detectCollisions
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public bool enableOverlapRecovery
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float height
	{
		 get { } //Length: 118
		 set { } //Length: 134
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

	public float minMoveDistance
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float radius
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float skinWidth
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float slopeLimit
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float stepOffset
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public Vector3 velocity
	{
		 get { } //Length: 144
	}

	public CharacterController() { }

	public Vector3 get_center() { }

	private static void get_center_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public CollisionFlags get_collisionFlags() { }

	private static CollisionFlags get_collisionFlags_Injected(IntPtr _unity_self) { }

	public bool get_detectCollisions() { }

	private static bool get_detectCollisions_Injected(IntPtr _unity_self) { }

	public bool get_enableOverlapRecovery() { }

	private static bool get_enableOverlapRecovery_Injected(IntPtr _unity_self) { }

	public float get_height() { }

	private static float get_height_Injected(IntPtr _unity_self) { }

	[NativeName("IsGrounded")]
	public bool get_isGrounded() { }

	private static bool get_isGrounded_Injected(IntPtr _unity_self) { }

	internal bool get_isSupported() { }

	private static bool get_isSupported_Injected(IntPtr _unity_self) { }

	public float get_minMoveDistance() { }

	private static float get_minMoveDistance_Injected(IntPtr _unity_self) { }

	public float get_radius() { }

	private static float get_radius_Injected(IntPtr _unity_self) { }

	public float get_skinWidth() { }

	private static float get_skinWidth_Injected(IntPtr _unity_self) { }

	public float get_slopeLimit() { }

	private static float get_slopeLimit_Injected(IntPtr _unity_self) { }

	public float get_stepOffset() { }

	private static float get_stepOffset_Injected(IntPtr _unity_self) { }

	public Vector3 get_velocity() { }

	private static void get_velocity_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public CollisionFlags Move(Vector3 motion) { }

	private static CollisionFlags Move_Injected(IntPtr _unity_self, in Vector3 motion) { }

	public void set_center(Vector3 value) { }

	private static void set_center_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_detectCollisions(bool value) { }

	private static void set_detectCollisions_Injected(IntPtr _unity_self, bool value) { }

	public void set_enableOverlapRecovery(bool value) { }

	private static void set_enableOverlapRecovery_Injected(IntPtr _unity_self, bool value) { }

	public void set_height(float value) { }

	private static void set_height_Injected(IntPtr _unity_self, float value) { }

	public void set_minMoveDistance(float value) { }

	private static void set_minMoveDistance_Injected(IntPtr _unity_self, float value) { }

	public void set_radius(float value) { }

	private static void set_radius_Injected(IntPtr _unity_self, float value) { }

	public void set_skinWidth(float value) { }

	private static void set_skinWidth_Injected(IntPtr _unity_self, float value) { }

	public void set_slopeLimit(float value) { }

	private static void set_slopeLimit_Injected(IntPtr _unity_self, float value) { }

	public void set_stepOffset(float value) { }

	private static void set_stepOffset_Injected(IntPtr _unity_self, float value) { }

	public bool SimpleMove(Vector3 speed) { }

	private static bool SimpleMove_Injected(IntPtr _unity_self, in Vector3 speed) { }

}
