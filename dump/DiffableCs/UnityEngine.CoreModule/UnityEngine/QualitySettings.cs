namespace UnityEngine;

[NativeHeader("Runtime/Graphics/QualitySettings.h")]
[NativeHeader("Runtime/Misc/PlayerSettings.h")]
[StaticAccessor("GetQualitySettings()", StaticAccessorType::Dot (0))]
public sealed class QualitySettings : object
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<Int32, Int32> activeQualityLevelChanged; //Field offset: 0x0

	public static ColorSpace activeColorSpace
	{
		[NativeName("GetColorSpace")]
		[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
		 get { } //Length: 42
	}

	public static int antiAliasing
	{
		 set { } //Length: 49
	}

	public static ColorSpace desiredColorSpace
	{
		[NativeName("GetColorSpace")]
		[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
		 get { } //Length: 42
	}

	[NativeProperty("LODBias")]
	public static float lodBias
	{
		 get { } //Length: 42
		 set { } //Length: 58
	}

	[NativeProperty("QualitySettingsNames")]
	public static String[] names
	{
		 get { } //Length: 42
	}

	public static int pixelLightCount
	{
		 get { } //Length: 42
		 set { } //Length: 49
	}

	public static int vSyncCount
	{
		 set { } //Length: 49
	}

	[NativeName("GetColorSpace")]
	[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
	public static ColorSpace get_activeColorSpace() { }

	[NativeName("GetColorSpace")]
	[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
	public static ColorSpace get_desiredColorSpace() { }

	public static float get_lodBias() { }

	public static String[] get_names() { }

	public static int get_pixelLightCount() { }

	[NativeName("GetCurrentIndex")]
	public static int GetQualityLevel() { }

	[RequiredByNativeCode]
	internal static void OnActiveQualityLevelChanged(int previousQualityLevel, int currentQualityLevel) { }

	public static void set_antiAliasing(int value) { }

	public static void set_lodBias(float value) { }

	public static void set_pixelLightCount(int value) { }

	public static void set_vSyncCount(int value) { }

}
