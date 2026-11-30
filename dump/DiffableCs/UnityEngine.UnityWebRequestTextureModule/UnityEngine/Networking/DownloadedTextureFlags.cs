namespace UnityEngine.Networking;

[Flags]
public enum DownloadedTextureFlags : uint
{
	None = 0,
	Readable = 1,
	MipmapChain = 2,
	LinearColorSpace = 4,
}
