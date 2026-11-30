namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/UploadHandler/UploadHandlerFile.h")]
public sealed class UploadHandlerFile : UploadHandler
{

	public UploadHandlerFile(string filePath) { }

	[NativeThrows]
	private static IntPtr Create(UploadHandlerFile self, string filePath) { }

	private static IntPtr Create_Injected(UploadHandlerFile self, ref ManagedSpanWrapper filePath) { }

}
