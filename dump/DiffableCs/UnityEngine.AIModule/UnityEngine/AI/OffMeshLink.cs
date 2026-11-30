namespace UnityEngine.AI;

[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/OffMeshLink.html")]
[MovedFrom("UnityEngine")]
[Obsolete("The OffMeshLink component is no longer supported and will be removed. Use NavMeshLink instead.")]
public sealed class OffMeshLink : Behaviour
{

	[Obsolete("activated has been deprecated together with the class. Declare the object as NavMeshLink and use activated as before.")]
	public bool activated
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	[Obsolete("area has been deprecated together with the class. Declare the object as NavMeshLink and use area as before.")]
	public int area
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	[Obsolete("autoUpdatePositions has been deprecated together with the class. Declare the object as NavMeshLink and use autoUpdate instead.")]
	public bool autoUpdatePositions
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	[Obsolete("biDirectional has been deprecated together with the class. Declare the object as NavMeshLink and use bidirectional instead.")]
	public bool biDirectional
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	[Obsolete("costOverride has been deprecated together with the class. Declare the object as NavMeshLink and use costModifier instead.")]
	public float costOverride
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	[Obsolete("endTransform has been deprecated together with the class. Declare the object as NavMeshLink and use endTransform as before.")]
	public Transform endTransform
	{
		 get { } //Length: 144
		 set { } //Length: 186
	}

	[Obsolete("navMeshLayer has been deprecated together with the class. Declare the object as NavMeshLink and use area instead. (UnityUpgradable) -> area")]
	public int navMeshLayer
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	[Obsolete("occupied has been deprecated together with the class. Declare the object as NavMeshLink and use occupied as before.")]
	public bool occupied
	{
		 get { } //Length: 118
	}

	[Obsolete("startTransform has been deprecated together with the class. Declare the object as NavMeshLink and use startTransform as before.")]
	public Transform startTransform
	{
		 get { } //Length: 144
		 set { } //Length: 584
	}

	public OffMeshLink() { }

	public bool get_activated() { }

	private static bool get_activated_Injected(IntPtr _unity_self) { }

	public int get_area() { }

	private static int get_area_Injected(IntPtr _unity_self) { }

	public bool get_autoUpdatePositions() { }

	private static bool get_autoUpdatePositions_Injected(IntPtr _unity_self) { }

	public bool get_biDirectional() { }

	private static bool get_biDirectional_Injected(IntPtr _unity_self) { }

	public float get_costOverride() { }

	private static float get_costOverride_Injected(IntPtr _unity_self) { }

	public Transform get_endTransform() { }

	private static IntPtr get_endTransform_Injected(IntPtr _unity_self) { }

	public int get_navMeshLayer() { }

	public bool get_occupied() { }

	private static bool get_occupied_Injected(IntPtr _unity_self) { }

	public Transform get_startTransform() { }

	private static IntPtr get_startTransform_Injected(IntPtr _unity_self) { }

	public void set_activated(bool value) { }

	private static void set_activated_Injected(IntPtr _unity_self, bool value) { }

	public void set_area(int value) { }

	private static void set_area_Injected(IntPtr _unity_self, int value) { }

	public void set_autoUpdatePositions(bool value) { }

	private static void set_autoUpdatePositions_Injected(IntPtr _unity_self, bool value) { }

	public void set_biDirectional(bool value) { }

	private static void set_biDirectional_Injected(IntPtr _unity_self, bool value) { }

	public void set_costOverride(float value) { }

	private static void set_costOverride_Injected(IntPtr _unity_self, float value) { }

	public void set_endTransform(Transform value) { }

	private static void set_endTransform_Injected(IntPtr _unity_self, IntPtr value) { }

	public void set_navMeshLayer(int value) { }

	public void set_startTransform(Transform value) { }

	private static void set_startTransform_Injected(IntPtr _unity_self, IntPtr value) { }

	[Obsolete("UpdatePositions() has been deprecated together with the class. Declare the object as NavMeshLink and use UpdateLink() instead.")]
	public void UpdatePositions() { }

	private static void UpdatePositions_Injected(IntPtr _unity_self) { }

}
