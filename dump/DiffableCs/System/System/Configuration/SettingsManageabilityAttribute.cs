namespace System.Configuration;

[AttributeUsage(132)]
public sealed class SettingsManageabilityAttribute : Attribute
{

	public SettingsManageability Manageability
	{
		 get { } //Length: 44
	}

	public SettingsManageabilityAttribute(SettingsManageability manageability) { }

	public SettingsManageability get_Manageability() { }

}
