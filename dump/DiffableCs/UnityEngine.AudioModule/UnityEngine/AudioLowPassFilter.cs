namespace UnityEngine;

[RequireComponent(typeof(AudioBehaviour))]
public sealed class AudioLowPassFilter : Behaviour
{

	public AnimationCurve customCutoffCurve
	{
		 get { } //Length: 153
		 set { } //Length: 193
	}

	public float cutoffFrequency
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float lowpassResonanceQ
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public AudioLowPassFilter() { }

	public AnimationCurve get_customCutoffCurve() { }

	public float get_cutoffFrequency() { }

	private static float get_cutoffFrequency_Injected(IntPtr _unity_self) { }

	public float get_lowpassResonanceQ() { }

	private static float get_lowpassResonanceQ_Injected(IntPtr _unity_self) { }

	private AnimationCurve GetCustomLowpassLevelCurveCopy() { }

	private static IntPtr GetCustomLowpassLevelCurveCopy_Injected(IntPtr _unity_self) { }

	public void set_customCutoffCurve(AnimationCurve value) { }

	public void set_cutoffFrequency(float value) { }

	private static void set_cutoffFrequency_Injected(IntPtr _unity_self, float value) { }

	public void set_lowpassResonanceQ(float value) { }

	private static void set_lowpassResonanceQ_Injected(IntPtr _unity_self, float value) { }

	[NativeMethod(Name = "AudioLowPassFilterBindings::SetCustomLowpassLevelCurveHelper", IsFreeFunction = True)]
	[NativeThrows]
	private static void SetCustomLowpassLevelCurveHelper(AudioLowPassFilter source, AnimationCurve curve) { }

	private static void SetCustomLowpassLevelCurveHelper_Injected(IntPtr source, IntPtr curve) { }

}
