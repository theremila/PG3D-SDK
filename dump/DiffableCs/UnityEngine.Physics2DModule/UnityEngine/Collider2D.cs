namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/Collider2D.h")]
[RequireComponent(typeof(Transform))]
[RequiredByNativeCode(Optional = True)]
public class Collider2D : Behaviour
{

	public bool isTrigger
	{
		 set { } //Length: 134
	}

	public Vector2 offset
	{
		 set { } //Length: 128
	}

	public Collider2D() { }

	public void set_isTrigger(bool value) { }

	private static void set_isTrigger_Injected(IntPtr _unity_self, bool value) { }

	public void set_offset(Vector2 value) { }

	private static void set_offset_Injected(IntPtr _unity_self, in Vector2 value) { }

}
