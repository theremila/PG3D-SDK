//Type is in global namespace

public class CampaignSettingsForLevel
{
	[Header("Номер сцены (захардкожен в классе CampaignSettings)")]
	public int SceneNumber; //Field offset: 0x10
	[Header("Мобы в волнах, где спаунятся")]
	public List<Campaign5_Settings_WaveData> MobsIdInWaves; //Field offset: 0x18
	[Header("Кол-во мобов в волне. 3 сложности - легкая, средняя, тяжелая")]
	public List<CampaignMobsInWave> mobsPerWave; //Field offset: 0x20
	[Header("Задержка перед следующей волной. 3 сложности")]
	public List<Int32> delayBeforeNextWaveInSeconds; //Field offset: 0x28
	[Header("Кол-во мобов которое спаунится за раз внутри волны. 3 сложности")]
	public List<Int32> mobsSpawnAtOnceInWave; //Field offset: 0x30
	[Header("Задержка между спаунами мобов внутри волны. 3 сложности")]
	public List<Int32> delayBetweenMobsSpawnsInSeconds; //Field offset: 0x38
	public int initialDelayBeforeLevelStartInSeconds; //Field offset: 0x40

	public CampaignSettingsForLevel() { }

}
