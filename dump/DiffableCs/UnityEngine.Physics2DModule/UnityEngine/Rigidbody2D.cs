namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/Rigidbody2D.h")]
[RequireComponent(typeof(Transform))]
public sealed class Rigidbody2D : Component
{

	public float angularVelocity
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public RigidbodyType2D bodyType
	{
		[NativeMethod("SetBodyType_Binding")]
		 set { } //Length: 131
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[ExcludeFromDocs]
	[Obsolete("isKinematic has been deprecated. Please use bodyType.", False)]
	public bool isKinematic
	{
		 set { } //Length: 132
	}

	public Vector2 linearVelocity
	{
		 get { } //Length: 135
		 set { } //Length: 128
	}

	public Rigidbody2D() { }

	[ExcludeFromDocs]
	public void AddForce(Vector2 force) { }

	[NativeMethod("AddForce")]
	private void AddForce_Internal(Vector2 force, ForceMode2D mode) { }

	private static void AddForce_Internal_Injected(IntPtr _unity_self, in Vector2 force, ForceMode2D mode) { }

	public float get_angularVelocity() { }

	private static float get_angularVelocity_Injected(IntPtr _unity_self) { }

	public Vector2 get_linearVelocity() { }

	private static void get_linearVelocity_Injected(IntPtr _unity_self, out Vector2 ret) { }

	public void set_angularVelocity(float value) { }

	private static void set_angularVelocity_Injected(IntPtr _unity_self, float value) { }

	[NativeMethod("SetBodyType_Binding")]
	public void set_bodyType(RigidbodyType2D value) { }

	private static void set_bodyType_Injected(IntPtr _unity_self, RigidbodyType2D value) { }

	public void set_isKinematic(bool value) { }

	public void set_linearVelocity(Vector2 value) { }

	private static void set_linearVelocity_Injected(IntPtr _unity_self, in Vector2 value) { }

}
