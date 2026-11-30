namespace CubicId.Sdk.UI;

public class UIManager : MonoBehaviour
{
	private Canvas _modalCanvas; //Field offset: 0x20
	private GameObject _currentPanel; //Field offset: 0x28
	private GameObject _currentPopup; //Field offset: 0x30
	private SessionManager _sessionManager; //Field offset: 0x38
	private GameObject _eventSystem; //Field offset: 0x40
	private CubicIdPackage _cubicIdPackage; //Field offset: 0x48
	private AudioSource _audioSource; //Field offset: 0x50
	private readonly Stack<GameObject> _windowsStack; //Field offset: 0x58
	[SerializeField]
	private Sprite _bloxelIcon; //Field offset: 0x60
	[SerializeField]
	private Sprite _cubicIcon; //Field offset: 0x68
	[Header("Panels")]
	public StartWindow startPanel; //Field offset: 0x70
	public LogInWindow loginPanel; //Field offset: 0x78
	public RegisterWindow registerPanel; //Field offset: 0x80
	public OtpEnterWindow otpEnterPanel; //Field offset: 0x88
	[Header("Popups")]
	public Popup faqPopup; //Field offset: 0x90
	public Popup emailInvalidPopup; //Field offset: 0x98
	public Popup captchaPopup; //Field offset: 0xA0
	public Popup requestSentPopup; //Field offset: 0xA8
	public Popup networkErrorPopup; //Field offset: 0xB0
	public Popup tooManyRequestsPopup; //Field offset: 0xB8
	public SubscriptionInfoPopup subscriptionInfoPopup; //Field offset: 0xC0
	public SubscriptionInfoPopup partnerAdsInfoPopup; //Field offset: 0xC8
	public Popup otpInvalidPopup; //Field offset: 0xD0
	public Popup otpIncorrectPopup; //Field offset: 0xD8
	public LoginSuccessPopup linkSuccessPopup; //Field offset: 0xE0
	public SwitchAccountPopup switchAccountPopup; //Field offset: 0xE8
	public AccountNotFoundPopup accountNotFoundPopup; //Field offset: 0xF0
	public RequestCodeAgainPopup requestCodeAgainPopup; //Field offset: 0xF8
	public CantRequestCodeAgainPopup cantRequestCodeAgainPopup; //Field offset: 0x100
	public OpenRegistrationPopup openRegistrationPopup; //Field offset: 0x108
	public ConfirmPlayerPopup confirmPlayerPopup; //Field offset: 0x110
	public ParentalConsentPopup parentalConsentPopup; //Field offset: 0x118
	[Header("Audio")]
	public AudioClip clickSound; //Field offset: 0x120

	internal AudioSource ClickAudioSource
	{
		internal get { } //Length: 239
	}

	internal CubicIdPackage CubicIdPackage
	{
		internal get { } //Length: 5
	}

	internal SessionManager SessionManager
	{
		internal get { } //Length: 5
	}

	public UIManager() { }

	private void ClearStack() { }

	public void Close() { }

	public void ClosePopup() { }

	private AudioSource CreateAudioSource() { }

	internal static void DeleteOtpLaterOpen() { }

	public void ExitClick() { }

	internal AudioSource get_ClickAudioSource() { }

	internal CubicIdPackage get_CubicIdPackage() { }

	internal SessionManager get_SessionManager() { }

	internal Sprite GetProjectIcon() { }

	public void Initialize(SessionManager sessionManager, CubicIdPackage cubicIdPackage) { }

	public void NavigateBack() { }

	private void OnDisable() { }

	public void OpenPackage() { }

	public void OpenPanel(MonoBehaviour panel) { }

	public void OpenPopup(MonoBehaviour popup) { }

	public void PanelBack() { }

	private void TryCreateEventSystem() { }

}
