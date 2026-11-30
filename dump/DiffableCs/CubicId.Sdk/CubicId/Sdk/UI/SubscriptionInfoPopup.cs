namespace CubicId.Sdk.UI;

public sealed class SubscriptionInfoPopup : Popup
{
	private const float MaxHeightRatio; //Field offset: 0x0
	private const float MinTextFontSize; //Field offset: 0x0
	private const float MinTextHeight; //Field offset: 0x0
	private readonly List<TMP_Text> _texts; //Field offset: 0x28
	private readonly List<Single> _baseFontSizes; //Field offset: 0x30
	private readonly List<LocalizeStringEvent> _localizers; //Field offset: 0x38
	private VerticalLayoutGroup _layout; //Field offset: 0x40
	private RectTransform _layoutRect; //Field offset: 0x48
	private RectTransform _canvasRect; //Field offset: 0x50

	public SubscriptionInfoPopup() { }

	private void Awake() { }

	public virtual void ButtonOkClick() { }

	private void FitToContent() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnLocalizedTextUpdated(string localizedText) { }

	private void ShrinkToScreen() { }

	private int TallestTextIndex() { }

	private float TextHeight(int index) { }

}
