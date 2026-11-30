namespace UnityEngine;

[NativeHeader("Runtime/Camera/HaloManager.h")]
[RequireComponent(typeof(Transform))]
internal sealed class Halo : Behaviour
{

	public Color color
	{
		 get { } //Length: 142
		 set { } //Length: 133
	}

	public float size
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public Halo() { }

	public Color get_color() { }

	private static void get_color_Injected(IntPtr _unity_self, out Color ret) { }

	public float get_size() { }

	private static float get_size_Injected(IntPtr _unity_self) { }

	public void set_color(Color value) { }

	private static void set_color_Injected(IntPtr _unity_self, in Color value) { }

	public void set_size(float value) { }

	private static void set_size_Injected(IntPtr _unity_self, float value) { }

}
