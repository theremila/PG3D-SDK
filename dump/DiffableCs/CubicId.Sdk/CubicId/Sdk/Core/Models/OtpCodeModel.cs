namespace CubicId.Sdk.Core.Models;

internal class OtpCodeModel
{
	[JsonProperty("otp")]
	internal OtpResponse serverOtpResponse; //Field offset: 0x10
	[JsonProperty("response_time")]
	internal DateTime otpResponseTime; //Field offset: 0x18

	internal bool IsCodeExpired
	{
		internal get { } //Length: 140
	}

	internal bool IsCodeMayBeRequestedAgain
	{
		internal get { } //Length: 131
	}

	public OtpCodeModel() { }

	internal bool get_IsCodeExpired() { }

	internal bool get_IsCodeMayBeRequestedAgain() { }

	internal TimeSpan GetTimeUntilRequestAgain() { }

}
