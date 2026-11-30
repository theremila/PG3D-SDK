namespace UnityEngine;

[NativeHeader("Runtime/Camera/Flare.h")]
public sealed class Flare : object
{
	[UsedByNativeCode]
	public struct FlareElement
	{
		[NativeName("m_ImageIndex")]
		public uint imageIndex; //Field offset: 0x0
		[NativeName("m_Position")]
		public float position; //Field offset: 0x4
		[NativeName("m_Size")]
		public float size; //Field offset: 0x8
		[NativeName("m_Color")]
		public Color color; //Field offset: 0xC
		[NativeName("m_UseLightColor")]
		public bool useLightColor; //Field offset: 0x1C
		[NativeName("m_Rotate")]
		public bool rotate; //Field offset: 0x1D
		[NativeName("m_Zoom")]
		public bool zoom; //Field offset: 0x1E
		[NativeName("m_Fade")]
		public bool fade; //Field offset: 0x1F

	}


	internal FlareElement[] elements
	{
		internal get { } //Length: 249
		internal set { } //Length: 260
	}

	internal Texture texture
	{
		internal get { } //Length: 144
		internal set { } //Length: 186
	}

	internal int textureLayout
	{
		internal get { } //Length: 118
		internal set { } //Length: 131
	}

	internal bool useFog
	{
		internal get { } //Length: 118
		internal set { } //Length: 134
	}

	public Flare() { }

	internal FlareElement[] get_elements() { }

	private static void get_elements_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	internal Texture get_texture() { }

	private static IntPtr get_texture_Injected(IntPtr _unity_self) { }

	internal int get_textureLayout() { }

	private static int get_textureLayout_Injected(IntPtr _unity_self) { }

	internal bool get_useFog() { }

	private static bool get_useFog_Injected(IntPtr _unity_self) { }

	private static void Internal_Create(Flare self) { }

	internal void set_elements(FlareElement[] value) { }

	private static void set_elements_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	internal void set_texture(Texture value) { }

	private static void set_texture_Injected(IntPtr _unity_self, IntPtr value) { }

	internal void set_textureLayout(int value) { }

	private static void set_textureLayout_Injected(IntPtr _unity_self, int value) { }

	internal void set_useFog(bool value) { }

	private static void set_useFog_Injected(IntPtr _unity_self, bool value) { }

}
