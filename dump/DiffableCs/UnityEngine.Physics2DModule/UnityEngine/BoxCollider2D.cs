namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/BoxCollider2D.h")]
public sealed class BoxCollider2D : Collider2D
{

	public Vector2 size
	{
		 set { } //Length: 128
	}

	public void set_size(Vector2 value) { }

	private static void set_size_Injected(IntPtr _unity_self, in Vector2 value) { }

}
