//Type is in global namespace

public class DefendTheTowerWave
{
	public string bossId; //Field offset: 0x10
	public float mobHpCoeff; //Field offset: 0x18
	public float mobDamageCoeff; //Field offset: 0x1C
	public float playerHp; //Field offset: 0x20
	public float playerDamageCoeff; //Field offset: 0x24
	public List<DefendTheTowerWaveSpawnPointSettings> spawnPoints; //Field offset: 0x28

	public DefendTheTowerWave() { }

}
