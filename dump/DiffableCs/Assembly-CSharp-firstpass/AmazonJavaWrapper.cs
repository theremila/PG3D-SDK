//Type is in global namespace

[Obfuscation(Exclude = True)]
public class AmazonJavaWrapper : IDisposable
{

	public AmazonJavaWrapper() { }

	public void Call(string method, Object[] args) { }

	public ReturnType Call(string method, Object[] args) { }

	public void CallStatic(string method, Object[] args) { }

	public ReturnType CallStatic(string method, Object[] args) { }

	public override void Dispose() { }

	public FieldType Get(string fieldName) { }

	public object getJavaObject() { }

	public IntPtr GetRawClass() { }

	public IntPtr GetRawObject() { }

	public FieldType GetStatic(string fieldName) { }

	public void Set(string fieldName, FieldType type) { }

	public void SetStatic(string fieldName, FieldType type) { }

}
