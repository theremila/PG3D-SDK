namespace UnityEngine.UIElements.UIR;

internal class RenderTreeCompositor : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DrawOperation> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal DrawOperation <.ctor>b__7_0() { }

	}

	private class DrawOperation
	{
		private DrawOperationType m_Type; //Field offset: 0x10
		private VisualElement m_VisualElement; //Field offset: 0x18
		private RenderTree m_RenderTree; //Field offset: 0x20
		private PostProcessingPass m_FilterPass; //Field offset: 0x28
		private int m_FilterPassIndex; //Field offset: 0x80
		private FilterFunction m_Filter; //Field offset: 0x88
		public RectInt bounds; //Field offset: 0xF8
		public RectInt drawSourceBounds; //Field offset: 0x108
		public Vector4 drawSourceTexOffsets; //Field offset: 0x118
		public AtlasBlock dstAtlasBlock; //Field offset: 0x128
		public TextureId dstTextureId; //Field offset: 0x158
		public DrawOperation parent; //Field offset: 0x160
		public DrawOperation firstChild; //Field offset: 0x168
		public DrawOperation lastChild; //Field offset: 0x170
		public DrawOperation prevSibling; //Field offset: 0x178
		public DrawOperation nextSibling; //Field offset: 0x180

		public FilterFunction filter
		{
			 get { } //Length: 80
		}

		public PostProcessingPass FilterPass
		{
			 get { } //Length: 53
		}

		public int FilterPassIndex
		{
			 get { } //Length: 7
		}

		public RenderTree renderTree
		{
			 get { } //Length: 5
		}

		public DrawOperationType type
		{
			 get { } //Length: 4
		}

		public VisualElement visualElement
		{
			 get { } //Length: 5
		}

		public DrawOperation() { }

		public void AddChild(DrawOperation op) { }

		public FilterFunction get_filter() { }

		public PostProcessingPass get_FilterPass() { }

		public int get_FilterPassIndex() { }

		public RenderTree get_renderTree() { }

		public DrawOperationType get_type() { }

		public VisualElement get_visualElement() { }

		public void Init(VisualElement ve, in PostProcessingPass filterPass, int filterPassIndex, FilterFunction filter) { }

		public void Init(RenderTree renderTree) { }

		private void InitPointers() { }

		public void Reset() { }

	}

	private enum DrawOperationType : int
	{
		Undefined = 0,
		RenderTree = 1,
		Effect = 2,
	}

	private static Vector4[] s_UVRects; //Field offset: 0x0
	private readonly RenderTreeManager m_RenderTreeManager; //Field offset: 0x10
	private DrawOperation m_RootOperation; //Field offset: 0x18
	private List<RenderTexture> m_AllocatedTextures; //Field offset: 0x20
	private MaterialPropertyBlock m_Block; //Field offset: 0x28
	private ObjectPool<DrawOperation> m_DrawOperationPool; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <disposed>k__BackingField; //Field offset: 0x38

	protected private bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static RenderTreeCompositor() { }

	public RenderTreeCompositor(RenderTreeManager owner) { }

	private void AddChildrenOperations_DepthFirst(DrawOperation parentOperation, RenderTree renderTree) { }

	private void ApplyEffectParameters(PostProcessingPass effect, FilterFunction filter, VisualElement source, bool readsGamma) { }

	private void AssignTextureIds_DepthFirst(DrawOperation op) { }

	private void BuildDrawOperationTree(RenderTree rootRenderTree) { }

	private void CleanupOperation_PostOrder(DrawOperation op) { }

	private void CleanupOperationTree() { }

	protected void Dispose(bool disposing) { }

	public override void Dispose() { }

	private void ExecuteDrawOperation_PostOrder(DrawOperation op) { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	private static PostProcessingMargins GetReadMargins(PostProcessingPass effect, FilterFunction func) { }

	private static PostProcessingMargins GetWriteMargins(PostProcessingPass effect, FilterFunction func) { }

	public void RenderNestedPasses() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	public void Update(RenderTree rootRenderTree) { }

	private void UpdateDrawBounds_PostOrder(DrawOperation op) { }

}
