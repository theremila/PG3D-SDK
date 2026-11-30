namespace UnityEngine;

[NativeHeader("Runtime/Camera/Flare.h")]
public sealed class LensFlare : Behaviour
{

	public float brightness
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public Color color
	{
		 get { } //Length: 142
		 set { } //Length: 133
	}

	internal bool directional
	{
		internal get { } //Length: 118
		internal set { } //Length: 134
	}

	public float fadeSpeed
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public Flare flare
	{
		 get { } //Length: 144
		 set { } //Length: 186
	}

	internal long ignoreLayers
	{
		internal get { } //Length: 118
		internal set { } //Length: 133
	}

	public LensFlare() { }

	public float get_brightness() { }

	private static float get_brightness_Injected(IntPtr _unity_self) { }

	public Color get_color() { }

	private static void get_color_Injected(IntPtr _unity_self, out Color ret) { }

	internal bool get_directional() { }

	private static bool get_directional_Injected(IntPtr _unity_self) { }

	public float get_fadeSpeed() { }

	private static float get_fadeSpeed_Injected(IntPtr _unity_self) { }

	public Flare get_flare() { }

	private static IntPtr get_flare_Injected(IntPtr _unity_self) { }

	internal long get_ignoreLayers() { }

	private static long get_ignoreLayers_Injected(IntPtr _unity_self) { }

	public void set_brightness(float value) { }

	private static void set_brightness_Injected(IntPtr _unity_self, float value) { }

	public void set_color(Color value) { }

	private static void set_color_Injected(IntPtr _unity_self, in Color value) { }

	internal void set_directional(bool value) { }

	private static void set_directional_Injected(IntPtr _unity_self, bool value) { }

	public void set_fadeSpeed(float value) { }

	private static void set_fadeSpeed_Injected(IntPtr _unity_self, float value) { }

	public void set_flare(Flare value) { }

	private static void set_flare_Injected(IntPtr _unity_self, IntPtr value) { }

	internal void set_ignoreLayers(long value) { }

	private static void set_ignoreLayers_Injected(IntPtr _unity_self, long value) { }

}
