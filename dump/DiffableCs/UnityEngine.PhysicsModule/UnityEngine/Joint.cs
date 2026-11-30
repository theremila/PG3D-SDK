namespace UnityEngine;

[NativeClass("Unity::Joint")]
[NativeHeader("Modules/Physics/Joint.h")]
public class Joint : Component
{

	public Vector3 anchor
	{
		 set { } //Length: 133
	}

	public bool autoConfigureConnectedAnchor
	{
		 set { } //Length: 134
	}

	public Rigidbody connectedBody
	{
		[NativeName("GetConnectedRigidbody")]
		 get { } //Length: 144
		[NativeName("SetConnectedRigidbody")]
		 set { } //Length: 186
	}

	public Joint() { }

	[NativeName("GetConnectedRigidbody")]
	public Rigidbody get_connectedBody() { }

	private static IntPtr get_connectedBody_Injected(IntPtr _unity_self) { }

	public void set_anchor(Vector3 value) { }

	private static void set_anchor_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_autoConfigureConnectedAnchor(bool value) { }

	private static void set_autoConfigureConnectedAnchor_Injected(IntPtr _unity_self, bool value) { }

	[NativeName("SetConnectedRigidbody")]
	public void set_connectedBody(Rigidbody value) { }

	private static void set_connectedBody_Injected(IntPtr _unity_self, IntPtr value) { }

}
