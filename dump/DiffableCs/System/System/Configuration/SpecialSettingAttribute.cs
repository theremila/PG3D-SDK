namespace System.Configuration;

[AttributeUsage(132)]
public sealed class SpecialSettingAttribute : Attribute
{

	public SpecialSetting SpecialSetting
	{
		 get { } //Length: 44
	}

	public SpecialSettingAttribute(SpecialSetting specialSetting) { }

	public SpecialSetting get_SpecialSetting() { }

}
