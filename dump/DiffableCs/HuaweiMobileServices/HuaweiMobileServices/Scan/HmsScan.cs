namespace HuaweiMobileServices.Scan;

public class HmsScan : JavaObjectWrapper
{
	internal class AddressInfo : JavaObjectWrapper
	{
		private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

		public String[] GetAddressDetails
		{
			 get { } //Length: 87
		}

		public int GetAddressType
		{
			 get { } //Length: 103
		}

		public static int OFFICE_TYPE
		{
			 get { } //Length: 130
		}

		public static int OTHER_USE_TYPE
		{
			 get { } //Length: 130
		}

		public static int RESIDENTIAL_USE_TYPE
		{
			 get { } //Length: 130
		}

		private static AddressInfo() { }

		public AddressInfo(AndroidJavaObject javaObject) { }

		public AddressInfo() { }

		public String[] get_GetAddressDetails() { }

		public int get_GetAddressType() { }

		public static int get_OFFICE_TYPE() { }

		public static int get_OTHER_USE_TYPE() { }

		public static int get_RESIDENTIAL_USE_TYPE() { }

	}

	internal class ContactDetail : JavaObjectWrapper
	{

		public IList<AddressInfo> GetAddressesInfos
		{
			 get { } //Length: 103
		}

		public string GetCompany
		{
			 get { } //Length: 87
		}

		public String[] GetContactLinks
		{
			 get { } //Length: 87
		}

		public IList<EmailContent> GetEmailContents
		{
			 get { } //Length: 103
		}

		public PeopleName GetPeopleName
		{
			 get { } //Length: 103
		}

		public IList<TelPhoneNumber> GetTelPhoneNumbers
		{
			 get { } //Length: 103
		}

		public string GetTitle
		{
			 get { } //Length: 87
		}

		public ContactDetail(AndroidJavaObject javaObject) { }

		public ContactDetail() { }

		public IList<AddressInfo> get_GetAddressesInfos() { }

		public string get_GetCompany() { }

		public String[] get_GetContactLinks() { }

		public IList<EmailContent> get_GetEmailContents() { }

		public PeopleName get_GetPeopleName() { }

		public IList<TelPhoneNumber> get_GetTelPhoneNumbers() { }

		public string get_GetTitle() { }

	}

	internal class DriverInfo : JavaObjectWrapper
	{

		public string GetAvenue
		{
			 get { } //Length: 87
		}

		public string GetCertificateNumber
		{
			 get { } //Length: 87
		}

		public string GetCertificateType
		{
			 get { } //Length: 87
		}

		public string GetCity
		{
			 get { } //Length: 87
		}

		public string GetCountryOfIssue
		{
			 get { } //Length: 87
		}

		public string GetDateOfBirth
		{
			 get { } //Length: 87
		}

		public string GetDateOfExpire
		{
			 get { } //Length: 87
		}

		public string GetDateOfIssue
		{
			 get { } //Length: 87
		}

		public string GetFamilyName
		{
			 get { } //Length: 87
		}

		public string GetGivenName
		{
			 get { } //Length: 87
		}

		public string GetMiddleName
		{
			 get { } //Length: 87
		}

		public string GetProvince
		{
			 get { } //Length: 87
		}

		public string GetSex
		{
			 get { } //Length: 87
		}

		public string GetZipCode
		{
			 get { } //Length: 87
		}

		public DriverInfo(AndroidJavaObject javaObject) { }

		public DriverInfo() { }

		public string get_GetAvenue() { }

		public string get_GetCertificateNumber() { }

		public string get_GetCertificateType() { }

		public string get_GetCity() { }

		public string get_GetCountryOfIssue() { }

		public string get_GetDateOfBirth() { }

		public string get_GetDateOfExpire() { }

		public string get_GetDateOfIssue() { }

		public string get_GetFamilyName() { }

		public string get_GetGivenName() { }

		public string get_GetMiddleName() { }

		public string get_GetProvince() { }

		public string get_GetSex() { }

		public string get_GetZipCode() { }

	}

	internal class EmailContent : JavaObjectWrapper
	{
		private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

		public string GetAddressInfo
		{
			 get { } //Length: 87
		}

		public int GetAddressType
		{
			 get { } //Length: 103
		}

		public string GetBodyInfo
		{
			 get { } //Length: 87
		}

		public string GetSubjectInfo
		{
			 get { } //Length: 87
		}

		public static int OFFICE_USE_TYPE
		{
			 get { } //Length: 130
		}

		public static int OTHER_USE_TYPE
		{
			 get { } //Length: 130
		}

		public static int RESIDENTIAL_USE_TYPE
		{
			 get { } //Length: 130
		}

		private static EmailContent() { }

		public EmailContent(AndroidJavaObject javaObject) { }

		public EmailContent() { }

		public string get_GetAddressInfo() { }

		public int get_GetAddressType() { }

		public string get_GetBodyInfo() { }

		public string get_GetSubjectInfo() { }

		public static int get_OFFICE_USE_TYPE() { }

		public static int get_OTHER_USE_TYPE() { }

		public static int get_RESIDENTIAL_USE_TYPE() { }

	}

	internal class EventInfo : JavaObjectWrapper
	{

		public string GetAbstractInfo
		{
			 get { } //Length: 87
		}

		public EventTime GetBeginTime
		{
			 get { } //Length: 103
		}

		public EventTime GetCloseTime
		{
			 get { } //Length: 103
		}

		public string GetCondition
		{
			 get { } //Length: 87
		}

		public string GetPlaceInfo
		{
			 get { } //Length: 87
		}

		public string GetSponsor
		{
			 get { } //Length: 87
		}

		public string GetTheme
		{
			 get { } //Length: 87
		}

		public EventInfo(AndroidJavaObject javaObject) { }

		public EventInfo() { }

		public string get_GetAbstractInfo() { }

		public EventTime get_GetBeginTime() { }

		public EventTime get_GetCloseTime() { }

		public string get_GetCondition() { }

		public string get_GetPlaceInfo() { }

		public string get_GetSponsor() { }

		public string get_GetTheme() { }

	}

	internal class EventTime : JavaObjectWrapper
	{

		public int GetDay
		{
			 get { } //Length: 103
		}

		public int GetHours
		{
			 get { } //Length: 103
		}

		public int GetMinutes
		{
			 get { } //Length: 103
		}

		public int GetMonth
		{
			 get { } //Length: 103
		}

		public string GetOriginalValue
		{
			 get { } //Length: 87
		}

		public int GetSeconds
		{
			 get { } //Length: 103
		}

		public int GetYear
		{
			 get { } //Length: 103
		}

		public bool IsUTCTime
		{
			 get { } //Length: 103
		}

		public EventTime(AndroidJavaObject javaObject) { }

		public EventTime() { }

		public int get_GetDay() { }

		public int get_GetHours() { }

		public int get_GetMinutes() { }

		public int get_GetMonth() { }

		public string get_GetOriginalValue() { }

		public int get_GetSeconds() { }

		public int get_GetYear() { }

		public bool get_IsUTCTime() { }

	}

	internal class LinkUrl : JavaObjectWrapper
	{

		public double GetLinkValue
		{
			 get { } //Length: 103
		}

		public double GetTheme
		{
			 get { } //Length: 103
		}

		public LinkUrl(AndroidJavaObject javaObject) { }

		public LinkUrl() { }

		public double get_GetLinkValue() { }

		public double get_GetTheme() { }

	}

	internal class LocationCoordinate : JavaObjectWrapper
	{

		public double GetLatitude
		{
			 get { } //Length: 103
		}

		public double GetLongitude
		{
			 get { } //Length: 103
		}

		public LocationCoordinate(AndroidJavaObject javaObject) { }

		public LocationCoordinate() { }

		public double get_GetLatitude() { }

		public double get_GetLongitude() { }

	}

	internal class PeopleName : JavaObjectWrapper
	{

		public string GetFamilyName
		{
			 get { } //Length: 87
		}

		public string GetFullName
		{
			 get { } //Length: 87
		}

		public string GetGivenName
		{
			 get { } //Length: 87
		}

		public string GetMiddleName
		{
			 get { } //Length: 87
		}

		public string GetNamePrefix
		{
			 get { } //Length: 87
		}

		public string GetNameSuffix
		{
			 get { } //Length: 87
		}

		public string GetSpelling
		{
			 get { } //Length: 87
		}

		public PeopleName(AndroidJavaObject javaObject) { }

		public PeopleName() { }

		public string get_GetFamilyName() { }

		public string get_GetFullName() { }

		public string get_GetGivenName() { }

		public string get_GetMiddleName() { }

		public string get_GetNamePrefix() { }

		public string get_GetNameSuffix() { }

		public string get_GetSpelling() { }

	}

	internal class SmsContent : JavaObjectWrapper
	{

		public string GetDestPhoneNumber
		{
			 get { } //Length: 87
		}

		public string GetMsgContent
		{
			 get { } //Length: 87
		}

		public SmsContent(AndroidJavaObject javaObject) { }

		public SmsContent() { }

		public string get_GetDestPhoneNumber() { }

		public string get_GetMsgContent() { }

	}

	internal class TelPhoneNumber : JavaObjectWrapper
	{
		private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

		public static int CELLPHONE_NUMBER_USE_TYPE
		{
			 get { } //Length: 130
		}

		public static int FAX_USE_TYPE
		{
			 get { } //Length: 130
		}

		public string GetTelPhoneNumber
		{
			 get { } //Length: 87
		}

		public int GetUseType
		{
			 get { } //Length: 103
		}

		public static int OFFICE_USE_TYPE
		{
			 get { } //Length: 130
		}

		public static int OTHER_USE_TYPE
		{
			 get { } //Length: 130
		}

		public static int RESIDENTIAL_USE_TYPE
		{
			 get { } //Length: 130
		}

		private static TelPhoneNumber() { }

		public TelPhoneNumber(AndroidJavaObject javaObject) { }

		public TelPhoneNumber() { }

		public static int get_CELLPHONE_NUMBER_USE_TYPE() { }

		public static int get_FAX_USE_TYPE() { }

		public string get_GetTelPhoneNumber() { }

		public int get_GetUseType() { }

		public static int get_OFFICE_USE_TYPE() { }

		public static int get_OTHER_USE_TYPE() { }

		public static int get_RESIDENTIAL_USE_TYPE() { }

	}

	internal class WiFiConnectionInfo : JavaObjectWrapper
	{
		private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

		public int GetCipherMode
		{
			 get { } //Length: 103
		}

		public string GetPassword
		{
			 get { } //Length: 87
		}

		public string GetSsidNumber
		{
			 get { } //Length: 87
		}

		public static int NO_PASSWORD_MODE_TYPE
		{
			 get { } //Length: 130
		}

		public static int SAE_MODE_TYPE
		{
			 get { } //Length: 130
		}

		public static int WEP_MODE_TYPE
		{
			 get { } //Length: 130
		}

		public static int WPA_MODE_TYPE
		{
			 get { } //Length: 130
		}

		private static WiFiConnectionInfo() { }

		public WiFiConnectionInfo(AndroidJavaObject javaObject) { }

		public WiFiConnectionInfo() { }

		public int get_GetCipherMode() { }

		public string get_GetPassword() { }

		public string get_GetSsidNumber() { }

		public static int get_NO_PASSWORD_MODE_TYPE() { }

		public static int get_SAE_MODE_TYPE() { }

		public static int get_WEP_MODE_TYPE() { }

		public static int get_WPA_MODE_TYPE() { }

	}

	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public static int ALL_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int ARTICLE_NUMBER_FORM
	{
		 get { } //Length: 130
	}

	public static int AZTEC_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int CODABAR_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int CODE128_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int CODE39_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int CODE93_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int CONTACT_DETAIL_FORM
	{
		 get { } //Length: 130
	}

	public static int DATAMATRIX_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int DRIVER_INFO_FORM
	{
		 get { } //Length: 130
	}

	public static int EAN13_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int EAN8_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int EMAIL_CONTENT_FORM
	{
		 get { } //Length: 130
	}

	public static int EVENT_INFO_FORM
	{
		 get { } //Length: 130
	}

	public static int FORMAT_UNKNOWN
	{
		 get { } //Length: 130
	}

	public Rect GetBorderRect
	{
		 get { } //Length: 103
	}

	public ContactDetail GetContactDetail
	{
		 get { } //Length: 103
	}

	public Point[] GetCornerPoints
	{
		 get { } //Length: 103
	}

	public DriverInfo GetDriverInfo
	{
		 get { } //Length: 103
	}

	public EmailContent GetEmailContent
	{
		 get { } //Length: 103
	}

	public EventInfo GetEventInfo
	{
		 get { } //Length: 103
	}

	public LinkUrl GetLinkUrl
	{
		 get { } //Length: 103
	}

	public LinkUrl GetLocationCoordinate
	{
		 get { } //Length: 103
	}

	public AndroidBitmap GetOriginalBitmap
	{
		 get { } //Length: 103
	}

	public string GetOriginalValue
	{
		 get { } //Length: 87
	}

	public Byte[] GetOriginValueByte
	{
		 get { } //Length: 103
	}

	public int GetScanType
	{
		 get { } //Length: 103
	}

	public int GetScanTypeForm
	{
		 get { } //Length: 103
	}

	public string GetShowResult
	{
		 get { } //Length: 87
	}

	public SmsContent GetSmsContent
	{
		 get { } //Length: 103
	}

	public TelPhoneNumber GetTelPhoneNumber
	{
		 get { } //Length: 103
	}

	public WiFiConnectionInfo GetWifiConnectionInfo
	{
		 get { } //Length: 103
	}

	public double GetZoomValue
	{
		 get { } //Length: 103
	}

	public static int ISBN_NUMBER_FORM
	{
		 get { } //Length: 130
	}

	public static int ITF14_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int LOCATION_COORDINATE_FORM
	{
		 get { } //Length: 130
	}

	public static int OTHER_FORM
	{
		 get { } //Length: 130
	}

	public static int PDF417_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int PURE_TEXT_FORM
	{
		 get { } //Length: 130
	}

	public static int QRCODE_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int SMS_FORM
	{
		 get { } //Length: 130
	}

	public static int TEL_PHONE_NUMBER_FORM
	{
		 get { } //Length: 130
	}

	public static int UPCCODE_A_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int UPCCODE_E_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int URL_FORM
	{
		 get { } //Length: 130
	}

	public static int WIFI_CONNECT_INFO_FORM
	{
		 get { } //Length: 130
	}

	private static HmsScan() { }

	public HmsScan(AndroidJavaObject javaObject) { }

	public HmsScan() { }

	public static int get_ALL_SCAN_TYPE() { }

	public static int get_ARTICLE_NUMBER_FORM() { }

	public static int get_AZTEC_SCAN_TYPE() { }

	public static int get_CODABAR_SCAN_TYPE() { }

	public static int get_CODE128_SCAN_TYPE() { }

	public static int get_CODE39_SCAN_TYPE() { }

	public static int get_CODE93_SCAN_TYPE() { }

	public static int get_CONTACT_DETAIL_FORM() { }

	public static int get_DATAMATRIX_SCAN_TYPE() { }

	public static int get_DRIVER_INFO_FORM() { }

	public static int get_EAN13_SCAN_TYPE() { }

	public static int get_EAN8_SCAN_TYPE() { }

	public static int get_EMAIL_CONTENT_FORM() { }

	public static int get_EVENT_INFO_FORM() { }

	public static int get_FORMAT_UNKNOWN() { }

	public Rect get_GetBorderRect() { }

	public ContactDetail get_GetContactDetail() { }

	public Point[] get_GetCornerPoints() { }

	public DriverInfo get_GetDriverInfo() { }

	public EmailContent get_GetEmailContent() { }

	public EventInfo get_GetEventInfo() { }

	public LinkUrl get_GetLinkUrl() { }

	public LinkUrl get_GetLocationCoordinate() { }

	public AndroidBitmap get_GetOriginalBitmap() { }

	public string get_GetOriginalValue() { }

	public Byte[] get_GetOriginValueByte() { }

	public int get_GetScanType() { }

	public int get_GetScanTypeForm() { }

	public string get_GetShowResult() { }

	public SmsContent get_GetSmsContent() { }

	public TelPhoneNumber get_GetTelPhoneNumber() { }

	public WiFiConnectionInfo get_GetWifiConnectionInfo() { }

	public double get_GetZoomValue() { }

	public static int get_ISBN_NUMBER_FORM() { }

	public static int get_ITF14_SCAN_TYPE() { }

	public static int get_LOCATION_COORDINATE_FORM() { }

	public static int get_OTHER_FORM() { }

	public static int get_PDF417_SCAN_TYPE() { }

	public static int get_PURE_TEXT_FORM() { }

	public static int get_QRCODE_SCAN_TYPE() { }

	public static int get_SMS_FORM() { }

	public static int get_TEL_PHONE_NUMBER_FORM() { }

	public static int get_UPCCODE_A_SCAN_TYPE() { }

	public static int get_UPCCODE_E_SCAN_TYPE() { }

	public static int get_URL_FORM() { }

	public static int get_WIFI_CONNECT_INFO_FORM() { }

	public HmsScan SetZoomValue(double zoomValue) { }

}
