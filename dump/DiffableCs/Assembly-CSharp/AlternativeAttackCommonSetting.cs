//Type is in global namespace

public class AlternativeAttackCommonSetting
{
	[Header("ПРЕЖДЕ ЧЕМ РАБОТАТЬ С АТАКАМИ ДАЙ УНИКАЛЬНОЕ ЕМУ НАЗВАНИЕ!")]
	public string idAttack; //Field offset: 0x10
	public TriggerAlternativeAttackSetting triggerAlternativeAttackSettings; //Field offset: 0x18
	public AlternativeAttackSettings alternativeAttackSettings; //Field offset: 0x20

	public AlternativeAttackCommonSetting() { }

}
