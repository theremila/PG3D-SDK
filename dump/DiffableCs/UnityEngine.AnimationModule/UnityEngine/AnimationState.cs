namespace UnityEngine;

[NativeHeader("Modules/Animation/AnimationState.h")]
[UsedByNativeCode]
public sealed class AnimationState : TrackedReference
{
	public static class BindingsMarshaller
	{

		public static IntPtr ConvertToNative(AnimationState animationState) { }

	}


	public AnimationClip clip
	{
		 get { } //Length: 132
	}

	public int layer
	{
		 set { } //Length: 88
	}

	public float length
	{
		 get { } //Length: 81
	}

	public string name
	{
		 get { } //Length: 206
	}

	public float normalizedTime
	{
		 get { } //Length: 81
		 set { } //Length: 97
	}

	public float speed
	{
		 get { } //Length: 81
		 set { } //Length: 97
	}

	public float time
	{
		 get { } //Length: 81
		 set { } //Length: 97
	}

	public WrapMode wrapMode
	{
		 get { } //Length: 81
		 set { } //Length: 88
	}

	public AnimationState() { }

	public AnimationClip get_clip() { }

	private static IntPtr get_clip_Injected(IntPtr _unity_self) { }

	public float get_length() { }

	private static float get_length_Injected(IntPtr _unity_self) { }

	public string get_name() { }

	private static void get_name_Injected(IntPtr _unity_self, out ManagedSpanWrapper ret) { }

	public float get_normalizedTime() { }

	private static float get_normalizedTime_Injected(IntPtr _unity_self) { }

	public float get_speed() { }

	private static float get_speed_Injected(IntPtr _unity_self) { }

	public float get_time() { }

	private static float get_time_Injected(IntPtr _unity_self) { }

	public WrapMode get_wrapMode() { }

	private static WrapMode get_wrapMode_Injected(IntPtr _unity_self) { }

	public void set_layer(int value) { }

	private static void set_layer_Injected(IntPtr _unity_self, int value) { }

	public void set_normalizedTime(float value) { }

	private static void set_normalizedTime_Injected(IntPtr _unity_self, float value) { }

	public void set_speed(float value) { }

	private static void set_speed_Injected(IntPtr _unity_self, float value) { }

	public void set_time(float value) { }

	private static void set_time_Injected(IntPtr _unity_self, float value) { }

	public void set_wrapMode(WrapMode value) { }

	private static void set_wrapMode_Injected(IntPtr _unity_self, WrapMode value) { }

}
