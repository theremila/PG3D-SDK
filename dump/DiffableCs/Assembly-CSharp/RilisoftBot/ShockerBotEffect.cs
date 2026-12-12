namespace RilisoftBot;

public class ShockerBotEffect : MonoBehaviour
{
	public float damageInRadius; //Field offset: 0x20
	public float damageValue; //Field offset: 0x24
	private BaseBot 丁七三丏不业丟且丝; //Field offset: 0x28
	private float 丑一七丕且与七且丂; //Field offset: 0x30
	[Header("Shocker damage settings")]
	public float timeToRadiusDamage; //Field offset: 0x34
	[CompilerGenerated]
	private Action<世一世丝三丅丗东丏> 七业丞上上七丟丞丟; //Field offset: 0x38

	internal event Action<世一世丝三丅丗东丏> 七业丞上上七丟丞丟
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public ShockerBotEffect() { }

	private void Awake() { }

	private void Update() { }

	[CompilerGenerated]
	internal void 上丝与丐不且丕丈丒(Action<世一世丝三丅丗东丏> 丞丟丙丅下万丒丙七) { }

	private void 下不一万丙丁万丐丛(Transform 上世业且丁丝且丆丘) { }

	private void 下不一万丙丁万丐丛(Player_move_c 上世业且丁丝且丆丘) { }

	[CompilerGenerated]
	internal void 丛上丏丂不下丌专业(Action<世一世丝三丅丗东丏> 丞丟丙丅下万丒丙七) { }

}
