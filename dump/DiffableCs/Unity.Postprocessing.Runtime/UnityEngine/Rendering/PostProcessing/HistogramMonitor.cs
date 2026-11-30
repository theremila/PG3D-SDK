namespace UnityEngine.Rendering.PostProcessing;

public sealed class HistogramMonitor : Monitor
{
	internal enum Channel : int
	{
		Red = 0,
		Green = 1,
		Blue = 2,
		Master = 3,
	}

	private const int k_NumBins; //Field offset: 0x0
	private const int k_ThreadGroupSizeX; //Field offset: 0x0
	private const int k_ThreadGroupSizeY; //Field offset: 0x0
	public int width; //Field offset: 0x20
	public int height; //Field offset: 0x24
	public Channel channel; //Field offset: 0x28
	private ComputeBuffer m_Data; //Field offset: 0x30

	public HistogramMonitor() { }

	internal virtual bool NeedsHalfRes() { }

	internal virtual void OnDisable() { }

	internal virtual void Render(PostProcessRenderContext context) { }

	internal virtual bool ShaderResourcesAvailable(PostProcessRenderContext context) { }

}
