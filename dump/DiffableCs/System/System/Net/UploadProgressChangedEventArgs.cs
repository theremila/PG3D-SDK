namespace System.Net;

public class UploadProgressChangedEventArgs : ProgressChangedEventArgs
{
	[CompilerGenerated]
	private readonly long <BytesReceived>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <TotalBytesToReceive>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <BytesSent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <TotalBytesToSend>k__BackingField; //Field offset: 0x38

	internal UploadProgressChangedEventArgs(int progressPercentage, object userToken, long bytesSent, long totalBytesToSend, long bytesReceived, long totalBytesToReceive) { }

}
