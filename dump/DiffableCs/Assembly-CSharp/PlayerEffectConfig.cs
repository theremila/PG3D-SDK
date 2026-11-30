//Type is in global namespace

[CreateAssetMenu(fileName = "PlayerEffectConfig", menuName = "ScriptableObjects/PlayerEffectConfig", order = 1)]
internal sealed class PlayerEffectConfig : ScriptableObject
{
	private static PlayerEffectConfig _instance; //Field offset: 0x0
	[SerializeField]
	private List<PlayerEffectSettings> _listPlayerEffects; //Field offset: 0x18
	internal Dictionary<String, PlayerEffectSettings> dictionaryPlayerEffects; //Field offset: 0x20

	internal static PlayerEffectConfig Instance
	{
		internal get { } //Length: 273
	}

	public PlayerEffectConfig() { }

	internal static PlayerEffectConfig get_Instance() { }

	private void 东不丞东丂不丄不丕() { }

}
