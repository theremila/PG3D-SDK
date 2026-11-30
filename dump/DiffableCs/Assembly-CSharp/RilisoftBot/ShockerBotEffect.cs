namespace RilisoftBot;

public class ShockerBotEffect : MonoBehaviour
{
	public float damageInRadius; //Field offset: 0x20
	public float damageValue; //Field offset: 0x24
	private BaseBot 丞三丑丏丆丛三东且; //Field offset: 0x28
	private float 丘丈丌世业丆下丗业; //Field offset: 0x30
	[Header("Shocker damage settings")]
	public float timeToRadiusDamage; //Field offset: 0x34
	[CompilerGenerated]
	private Action<东与一丈丄丅丒丟丁> 七丘丒专丕丗下万丗; //Field offset: 0x38

	internal event Action<东与一丈丄丅丒丟丁> 七丘丒专丕丗下万丗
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
	internal void 丈丞丌东丂一且丐三(Action<东与一丈丄丅丒丟丁> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 三不丝一丌丂丕丗东(Action<东与一丈丄丅丒丟丁> 丞丟丟上七丗不下丐) { }

	private void 丗丏万业丗丏丅丛丏(Transform 下丑丞丛丛丏世丐丆) { }

	private void 丗丏万业丗丏丅丛丏(Player_move_c 下丑丞丛丛丏世丐丆) { }

}
