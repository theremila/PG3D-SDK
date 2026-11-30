namespace HuaweiMobileServices.Push;

public class RemoteMessage : JavaObjectWrapper
{
	internal class Notification : JavaObjectWrapper
	{

		public override bool AutoCancel
		{
			 get { } //Length: 103
		}

		public override Nullable<Int32> BadgeNumber
		{
			 get { } //Length: 103
		}

		public override string Body
		{
			 get { } //Length: 87
		}

		public override String[] BodyLocalizationArgs
		{
			 get { } //Length: 87
		}

		public override string BodyLocalizationKey
		{
			 get { } //Length: 87
		}

		public override string ChannelId
		{
			 get { } //Length: 87
		}

		public override string ClickAction
		{
			 get { } //Length: 87
		}

		public override string Color
		{
			 get { } //Length: 87
		}

		public override bool DefaultLight
		{
			 get { } //Length: 103
		}

		public override bool DefaultSound
		{
			 get { } //Length: 103
		}

		public override bool DefaultVibrate
		{
			 get { } //Length: 103
		}

		public override string Icon
		{
			 get { } //Length: 87
		}

		public override string ImageUrl
		{
			 get { } //Length: 87
		}

		public override Nullable<Int32> Importance
		{
			 get { } //Length: 103
		}

		public override string IntentUri
		{
			 get { } //Length: 87
		}

		public override string Link
		{
			 get { } //Length: 87
		}

		public override bool LocalOnly
		{
			 get { } //Length: 103
		}

		public override int NotifyId
		{
			 get { } //Length: 103
		}

		public override string Sound
		{
			 get { } //Length: 87
		}

		public override string Tag
		{
			 get { } //Length: 87
		}

		public override string Ticker
		{
			 get { } //Length: 87
		}

		public override string Title
		{
			 get { } //Length: 87
		}

		public override String[] TitleLocalizationArgs
		{
			 get { } //Length: 87
		}

		public override string TitleLocalizationKey
		{
			 get { } //Length: 87
		}

		public override Nullable<Int32> Visibility
		{
			 get { } //Length: 103
		}

		public override Nullable<Int64> When
		{
			 get { } //Length: 137
		}

		public Notification(AndroidJavaObject javaObject) { }

		public override bool get_AutoCancel() { }

		public override Nullable<Int32> get_BadgeNumber() { }

		public override string get_Body() { }

		public override String[] get_BodyLocalizationArgs() { }

		public override string get_BodyLocalizationKey() { }

		public override string get_ChannelId() { }

		public override string get_ClickAction() { }

		public override string get_Color() { }

		public override bool get_DefaultLight() { }

		public override bool get_DefaultSound() { }

		public override bool get_DefaultVibrate() { }

		public override string get_Icon() { }

		public override string get_ImageUrl() { }

		public override Nullable<Int32> get_Importance() { }

		public override string get_IntentUri() { }

		public override string get_Link() { }

		public override bool get_LocalOnly() { }

		public override int get_NotifyId() { }

		public override string get_Sound() { }

		public override string get_Tag() { }

		public override string get_Ticker() { }

		public override string get_Title() { }

		public override String[] get_TitleLocalizationArgs() { }

		public override string get_TitleLocalizationKey() { }

		public override Nullable<Int32> get_Visibility() { }

		public override Nullable<Int64> get_When() { }

	}

	public const int PRIORITY_UNKNOWN; //Field offset: 0x0
	public const int PRIORITY_HIGH; //Field offset: 0x0
	public const int PRIORITY_NORMAL; //Field offset: 0x0

	public string AnalyticInfo
	{
		 get { } //Length: 87
	}

	public Map<String, String> AnalyticInfoMap
	{
		 get { } //Length: 103
	}

	public string CollapseKey
	{
		 get { } //Length: 87
	}

	public string Data
	{
		 get { } //Length: 87
	}

	public string From
	{
		 get { } //Length: 87
	}

	public Notification GetNotification
	{
		 get { } //Length: 103
	}

	public string MessageId
	{
		 get { } //Length: 87
	}

	public string MessageType
	{
		 get { } //Length: 87
	}

	public int OriginalUrgency
	{
		 get { } //Length: 103
	}

	public long SentTime
	{
		 get { } //Length: 106
	}

	public string To
	{
		 get { } //Length: 87
	}

	public string Token
	{
		 get { } //Length: 87
	}

	public int Ttl
	{
		 get { } //Length: 103
	}

	public int Urgency
	{
		 get { } //Length: 103
	}

	public RemoteMessage(AndroidJavaObject javaObject) { }

	public string get_AnalyticInfo() { }

	public Map<String, String> get_AnalyticInfoMap() { }

	public string get_CollapseKey() { }

	public string get_Data() { }

	public string get_From() { }

	public Notification get_GetNotification() { }

	public string get_MessageId() { }

	public string get_MessageType() { }

	public int get_OriginalUrgency() { }

	public long get_SentTime() { }

	public string get_To() { }

	public string get_Token() { }

	public int get_Ttl() { }

	public int get_Urgency() { }

}
