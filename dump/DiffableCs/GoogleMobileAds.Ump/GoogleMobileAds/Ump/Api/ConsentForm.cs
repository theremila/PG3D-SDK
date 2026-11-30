namespace GoogleMobileAds.Ump.Api;

public class ConsentForm
{
	[CompilerGenerated]
	private sealed class <Load>c__AnonStorey0
	{
		private sealed class <Load>c__AnonStorey1
		{
			internal FormError error; //Field offset: 0x10
			internal <Load>c__AnonStorey0 <>f__ref$0; //Field offset: 0x18

			public <Load>c__AnonStorey1() { }

			internal void <>m__0() { }

		}

		internal Action<ConsentForm, FormError> formLoadCallback; //Field offset: 0x10
		internal IConsentFormClient client; //Field offset: 0x18

		public <Load>c__AnonStorey0() { }

		internal void <>m__0() { }

		internal void <>m__1(FormError error) { }

		internal void <>m__2() { }

	}

	[CompilerGenerated]
	private sealed class <LoadAndShowConsentFormIfRequired>c__AnonStorey4
	{
		private sealed class <LoadAndShowConsentFormIfRequired>c__AnonStorey5
		{
			internal FormError error; //Field offset: 0x10
			internal <LoadAndShowConsentFormIfRequired>c__AnonStorey4 <>f__ref$4; //Field offset: 0x18

			public <LoadAndShowConsentFormIfRequired>c__AnonStorey5() { }

			internal void <>m__0() { }

		}

		internal Action<FormError> onDismissed; //Field offset: 0x10

		public <LoadAndShowConsentFormIfRequired>c__AnonStorey4() { }

		internal void <>m__0(FormError error) { }

	}

	[CompilerGenerated]
	private sealed class <Show>c__AnonStorey2
	{
		private sealed class <Show>c__AnonStorey3
		{
			internal FormError error; //Field offset: 0x10
			internal <Show>c__AnonStorey2 <>f__ref$2; //Field offset: 0x18

			public <Show>c__AnonStorey3() { }

			internal void <>m__0() { }

		}

		internal Action<FormError> onDismissed; //Field offset: 0x10

		public <Show>c__AnonStorey2() { }

		internal void <>m__0(FormError error) { }

	}

	private IConsentFormClient _client; //Field offset: 0x10

	internal ConsentForm(IConsentFormClient client) { }

	public static void Load(Action<ConsentForm, FormError> formLoadCallback) { }

	public static void LoadAndShowConsentFormIfRequired(Action<FormError> onDismissed) { }

	public void Show(Action<FormError> onDismissed) { }

}
