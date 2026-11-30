//Type is in global namespace

internal sealed class SPViewComponentManualPromotion : SPViewComponentBase
{
	[SerializeField]
	private List<UIBasicSprite> patternRessivers; //Field offset: 0x58
	[SerializeField]
	private List<UIWidget> colorRessivers; //Field offset: 0x60
	[SerializeField]
	private string defaultPatternPath; //Field offset: 0x68
	[SerializeField]
	private string defaultColorHex; //Field offset: 0x70

	public SPViewComponentManualPromotion() { }

	public virtual void Setup(丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈) { }

}
