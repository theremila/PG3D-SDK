namespace System.Configuration;

[DefaultMember("Item")]
public abstract class SettingsBase
{

	public override SettingsContext Context
	{
		 get { } //Length: 44
	}

	public bool IsSynchronized
	{
		 get { } //Length: 44
	}

	public override object Item
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public override SettingsPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public override SettingsPropertyValueCollection PropertyValues
	{
		 get { } //Length: 44
	}

	public override SettingsProviderCollection Providers
	{
		 get { } //Length: 44
	}

	protected SettingsBase() { }

	public override SettingsContext get_Context() { }

	public bool get_IsSynchronized() { }

	public override object get_Item(string propertyName) { }

	public override SettingsPropertyCollection get_Properties() { }

	public override SettingsPropertyValueCollection get_PropertyValues() { }

	public override SettingsProviderCollection get_Providers() { }

	public void Initialize(SettingsContext context, SettingsPropertyCollection properties, SettingsProviderCollection providers) { }

	public override void Save() { }

	public override void set_Item(string propertyName, object value) { }

	public static SettingsBase Synchronized(SettingsBase settingsBase) { }

}
