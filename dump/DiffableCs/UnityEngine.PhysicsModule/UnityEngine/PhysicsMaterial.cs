namespace UnityEngine;

[NativeHeader("Modules/Physics/PhysicsMaterial.h")]
public class PhysicsMaterial : object
{

	public PhysicsMaterialCombine bounceCombine
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public float bounciness
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public float dynamicFriction
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public PhysicsMaterialCombine frictionCombine
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public float staticFriction
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public PhysicsMaterial() { }

	public PhysicsMaterial(string name) { }

	public PhysicsMaterialCombine get_bounceCombine() { }

	private static PhysicsMaterialCombine get_bounceCombine_Injected(IntPtr _unity_self) { }

	public float get_bounciness() { }

	private static float get_bounciness_Injected(IntPtr _unity_self) { }

	public float get_dynamicFriction() { }

	private static float get_dynamicFriction_Injected(IntPtr _unity_self) { }

	public PhysicsMaterialCombine get_frictionCombine() { }

	private static PhysicsMaterialCombine get_frictionCombine_Injected(IntPtr _unity_self) { }

	public float get_staticFriction() { }

	private static float get_staticFriction_Injected(IntPtr _unity_self) { }

	private static void Internal_CreateDynamicsMaterial(PhysicsMaterial mat, string name) { }

	private static void Internal_CreateDynamicsMaterial_Injected(PhysicsMaterial mat, ref ManagedSpanWrapper name) { }

	public void set_bounceCombine(PhysicsMaterialCombine value) { }

	private static void set_bounceCombine_Injected(IntPtr _unity_self, PhysicsMaterialCombine value) { }

	public void set_bounciness(float value) { }

	private static void set_bounciness_Injected(IntPtr _unity_self, float value) { }

	public void set_dynamicFriction(float value) { }

	private static void set_dynamicFriction_Injected(IntPtr _unity_self, float value) { }

	public void set_frictionCombine(PhysicsMaterialCombine value) { }

	private static void set_frictionCombine_Injected(IntPtr _unity_self, PhysicsMaterialCombine value) { }

	public void set_staticFriction(float value) { }

	private static void set_staticFriction_Injected(IntPtr _unity_self, float value) { }

}
