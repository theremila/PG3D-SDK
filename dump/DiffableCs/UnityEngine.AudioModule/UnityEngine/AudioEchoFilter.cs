namespace UnityEngine;

[RequireComponent(typeof(AudioBehaviour))]
public sealed class AudioEchoFilter : Behaviour
{

	public float decayRatio
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float delay
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float dryMix
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float wetMix
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public AudioEchoFilter() { }

	public float get_decayRatio() { }

	private static float get_decayRatio_Injected(IntPtr _unity_self) { }

	public float get_delay() { }

	private static float get_delay_Injected(IntPtr _unity_self) { }

	public float get_dryMix() { }

	private static float get_dryMix_Injected(IntPtr _unity_self) { }

	public float get_wetMix() { }

	private static float get_wetMix_Injected(IntPtr _unity_self) { }

	public void set_decayRatio(float value) { }

	private static void set_decayRatio_Injected(IntPtr _unity_self, float value) { }

	public void set_delay(float value) { }

	private static void set_delay_Injected(IntPtr _unity_self, float value) { }

	public void set_dryMix(float value) { }

	private static void set_dryMix_Injected(IntPtr _unity_self, float value) { }

	public void set_wetMix(float value) { }

	private static void set_wetMix_Injected(IntPtr _unity_self, float value) { }

}
