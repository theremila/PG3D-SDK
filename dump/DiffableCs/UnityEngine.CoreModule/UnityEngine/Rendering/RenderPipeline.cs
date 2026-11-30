namespace UnityEngine.Rendering;

public abstract class RenderPipeline
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <disposed>k__BackingField; //Field offset: 0x10

	public private bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal void Dispose() { }

	protected override void Dispose(bool disposing) { }

	[CompilerGenerated]
	public bool get_disposed() { }

	internal void InternalProcessRenderRequests(ScriptableRenderContext context, Camera camera, RequestData renderRequest) { }

	internal void InternalRender(ScriptableRenderContext context, List<Camera> cameras) { }

	protected private override bool IsRenderRequestSupported(Camera camera, RequestData data) { }

	protected override void ProcessRenderRequests(ScriptableRenderContext context, Camera camera, RequestData renderRequest) { }

	[Obsolete("Render with an array parameter is deprecated. Use Render with a list parameter instead. If you're extending the RenderPipeline class, override the Render method with a List parameter to perform rendering in order to avoid unnecessary allocations and copies. #from 6000.1", False)]
	protected override void Render(ScriptableRenderContext context, Camera[] cameras) { }

	protected override void Render(ScriptableRenderContext context, List<Camera> cameras) { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}
