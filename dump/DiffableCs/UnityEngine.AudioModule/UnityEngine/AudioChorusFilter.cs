namespace UnityEngine;

[RequireComponent(typeof(AudioBehaviour))]
public sealed class AudioChorusFilter : Behaviour
{

	public float delay
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float depth
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float dryMix
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	[Obsolete("Warning! Feedback is deprecated. This property does nothing.")]
	public float feedback
	{
		 get { } //Length: 87
		 set { } //Length: 83
	}

	public float rate
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float wetMix1
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float wetMix2
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float wetMix3
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public AudioChorusFilter() { }

	public float get_delay() { }

	private static float get_delay_Injected(IntPtr _unity_self) { }

	public float get_depth() { }

	private static float get_depth_Injected(IntPtr _unity_self) { }

	public float get_dryMix() { }

	private static float get_dryMix_Injected(IntPtr _unity_self) { }

	public float get_feedback() { }

	public float get_rate() { }

	private static float get_rate_Injected(IntPtr _unity_self) { }

	public float get_wetMix1() { }

	private static float get_wetMix1_Injected(IntPtr _unity_self) { }

	public float get_wetMix2() { }

	private static float get_wetMix2_Injected(IntPtr _unity_self) { }

	public float get_wetMix3() { }

	private static float get_wetMix3_Injected(IntPtr _unity_self) { }

	public void set_delay(float value) { }

	private static void set_delay_Injected(IntPtr _unity_self, float value) { }

	public void set_depth(float value) { }

	private static void set_depth_Injected(IntPtr _unity_self, float value) { }

	public void set_dryMix(float value) { }

	private static void set_dryMix_Injected(IntPtr _unity_self, float value) { }

	public void set_feedback(float value) { }

	public void set_rate(float value) { }

	private static void set_rate_Injected(IntPtr _unity_self, float value) { }

	public void set_wetMix1(float value) { }

	private static void set_wetMix1_Injected(IntPtr _unity_self, float value) { }

	public void set_wetMix2(float value) { }

	private static void set_wetMix2_Injected(IntPtr _unity_self, float value) { }

	public void set_wetMix3(float value) { }

	private static void set_wetMix3_Injected(IntPtr _unity_self, float value) { }

}
