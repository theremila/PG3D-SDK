namespace UnityEngine;

[NativeHeader("Runtime/Camera/Skybox.h")]
public sealed class Skybox : Behaviour
{

	public Material material
	{
		 get { } //Length: 144
		 set { } //Length: 186
	}

	public Material get_material() { }

	private static IntPtr get_material_Injected(IntPtr _unity_self) { }

	public void set_material(Material value) { }

	private static void set_material_Injected(IntPtr _unity_self, IntPtr value) { }

}
