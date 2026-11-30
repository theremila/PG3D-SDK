namespace UnityEngine;

[RequireComponent(typeof(AudioBehaviour))]
public sealed class AudioHighPassFilter : Behaviour
{

	public float cutoffFrequency
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float highpassResonanceQ
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public AudioHighPassFilter() { }

	public float get_cutoffFrequency() { }

	private static float get_cutoffFrequency_Injected(IntPtr _unity_self) { }

	public float get_highpassResonanceQ() { }

	private static float get_highpassResonanceQ_Injected(IntPtr _unity_self) { }

	public void set_cutoffFrequency(float value) { }

	private static void set_cutoffFrequency_Injected(IntPtr _unity_self, float value) { }

	public void set_highpassResonanceQ(float value) { }

	private static void set_highpassResonanceQ_Injected(IntPtr _unity_self, float value) { }

}
