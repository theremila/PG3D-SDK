namespace CubicId.Sdk.UI;

public sealed class OtpDigitField : MonoBehaviour
{
	public TMP_Text digitText; //Field offset: 0x20
	public GameObject placeholder; //Field offset: 0x28

	public OtpDigitField() { }

	public void EnablePlaceholder(bool enable) { }

	public void SetText(string text) { }

}
