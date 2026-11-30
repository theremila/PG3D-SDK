namespace UnityEngine.Jobs;

[NativeHeader("Runtime/Transform/ScriptBindings/TransformAccess.bindings.h")]
public struct TransformAccess
{
	private IntPtr hierarchy; //Field offset: 0x0
	private int index; //Field offset: 0x8

	public bool isValid
	{
		 get { } //Length: 8
	}

	public bool get_isValid() { }

	public void SetPositionAndRotation(Vector3 position, Quaternion rotation) { }

	[NativeMethod(Name = "TransformAccessBindings::SetPositionAndRotation", IsThreadSafe = True, IsFreeFunction = True, ThrowsException = True)]
	private static void SetPositionAndRotation_Internal(ref TransformAccess access, ref Vector3 position, ref Quaternion rotation) { }

}
