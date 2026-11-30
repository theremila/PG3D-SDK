namespace CubicId.Sdk.UI;

public class OtpCodeEnterView : MonoBehaviour
{
	private static readonly FieldInfo SoftKeyboardField; //Field offset: 0x0
	public List<OtpDigitField> otpFields; //Field offset: 0x20
	public TMP_InputField inputField; //Field offset: 0x28
	private bool _lastPollKbVisible; //Field offset: 0x30
	private bool _readOnlyForCancelGuard; //Field offset: 0x31
	private bool _cursorFixPending; //Field offset: 0x32

	private static OtpCodeEnterView() { }

	public OtpCodeEnterView() { }

	public string GetCode() { }

	public bool IsValid() { }

	public void OnDeselect() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnKeyboardStatusChanged(Status status) { }

	public void OnSelect() { }

	public void OnValueChanged(string value) { }

	public void Reset() { }

	private void TrySetSoftKeyboardCursorToEnd() { }

	private void Update() { }

	private void UpdateView(bool selected) { }

}
