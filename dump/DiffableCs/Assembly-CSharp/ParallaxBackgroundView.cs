//Type is in global namespace

internal sealed class ParallaxBackgroundView : PGBehaviour
{
	[SerializeField]
	private UIPanel panelScroll; //Field offset: 0x50
	[SerializeField]
	private ScrollViewHelper scrollHelper; //Field offset: 0x58
	[SerializeField]
	private UIWidget sizeWidget; //Field offset: 0x60
	[SerializeField]
	private Transform parallaxBG; //Field offset: 0x68
	[SerializeField]
	private Transform parallaxFG; //Field offset: 0x70
	[SerializeField]
	private Transform parallaxStart; //Field offset: 0x78
	[SerializeField]
	private Transform parallaxEnd; //Field offset: 0x80
	[SerializeField]
	private bool useVerticalParallax; //Field offset: 0x88
	[Header("Автоматический расчет")]
	[SerializeField]
	private bool useAutoCalculation; //Field offset: 0x89
	[SerializeField]
	private float bgTextureDelta; //Field offset: 0x8C
	[SerializeField]
	private float bgTextureWidth; //Field offset: 0x90
	[SerializeField]
	private float bgTextureWidthIndent; //Field offset: 0x94
	[SerializeField]
	private float bgTextureHeight; //Field offset: 0x98
	[SerializeField]
	private float bgTextureHeightIndent; //Field offset: 0x9C
	[Header("Ручные границы параллакса")]
	[SerializeField]
	private float parallaxMinPosition; //Field offset: 0xA0
	[SerializeField]
	private float parallaxMaxPosition; //Field offset: 0xA4
	[SerializeField]
	private float baseXPosition; //Field offset: 0xA8
	[SerializeField]
	private float baseYPosition; //Field offset: 0xAC
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0xB0

	public ParallaxBackgroundView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void 丄下世上与一丘丝丈(UIPanel 三丄上丁丛七丝丄丛) { }

	internal void 丏丅丁丙丂不专丌丞() { }

	private void 丛丑业丑万丂丐丄不(bool 一丅七东丐丐丆丙丅) { }

}
