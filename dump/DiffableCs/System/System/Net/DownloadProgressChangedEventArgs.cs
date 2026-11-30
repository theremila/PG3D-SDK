namespace System.Net;

public class DownloadProgressChangedEventArgs : ProgressChangedEventArgs
{
	[CompilerGenerated]
	private readonly long <BytesReceived>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <TotalBytesToReceive>k__BackingField; //Field offset: 0x28

	internal DownloadProgressChangedEventArgs(int progressPercentage, object userToken, long bytesReceived, long totalBytesToReceive) { }

}
