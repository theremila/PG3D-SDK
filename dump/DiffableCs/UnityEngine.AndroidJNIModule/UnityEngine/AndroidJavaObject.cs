namespace UnityEngine;

public class AndroidJavaObject : IDisposable
{
	private static bool enableDebugPrints; //Field offset: 0x0
	internal GlobalJavaObjectRef m_jobject; //Field offset: 0x10
	internal GlobalJavaObjectRef m_jclass; //Field offset: 0x18

	private void _AndroidJavaObject(string className, Object[] args) { }

	private void _AndroidJavaObject(IntPtr constructorID, Object[] args) { }

	protected ReturnType _Call(IntPtr methodID, Object[] args) { }

	protected ReturnType _Call(string methodName, Object[] args) { }

	protected void _Call(IntPtr methodID, Object[] args) { }

	protected void _Call(string methodName, Object[] args) { }

	protected ReturnType _CallStatic(IntPtr methodID, Object[] args) { }

	protected ReturnType _CallStatic(string methodName, Object[] args) { }

	protected void _CallStatic(IntPtr methodID, Object[] args) { }

	protected void _CallStatic(string methodName, Object[] args) { }

	protected FieldType _Get(IntPtr fieldID) { }

	protected FieldType _Get(string fieldName) { }

	protected IntPtr _GetRawClass() { }

	protected IntPtr _GetRawObject() { }

	protected FieldType _GetStatic(IntPtr fieldID) { }

	protected FieldType _GetStatic(string fieldName) { }

	public AndroidJavaObject(string className, Object[] args) { }

	internal AndroidJavaObject() { }

	public AndroidJavaObject(IntPtr jobject) { }

	internal static AndroidJavaClass AndroidJavaClassDeleteLocalRef(IntPtr jclass) { }

	internal static AndroidJavaObject AndroidJavaObjectDeleteLocalRef(IntPtr jobject) { }

	public ReturnType Call(string methodName, Object[] args) { }

	public void Call(string methodName, Object[] args) { }

	public void CallStatic(string methodName, Object[] args) { }

	public ReturnType CallStatic(string methodName, Object[] args) { }

	public AndroidJavaObject CloneReference() { }

	protected void DebugPrint(string msg) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	internal static ReturnType FromJavaArray(IntPtr jobject) { }

	internal static ReturnType FromJavaArrayDeleteLocalRef(IntPtr jobject) { }

	public FieldType Get(string fieldName) { }

	public IntPtr GetRawClass() { }

	public IntPtr GetRawObject() { }

	public FieldType GetStatic(string fieldName) { }

}
