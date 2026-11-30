//Type is in global namespace

internal sealed class HFMMatchEndAvatar : PGBehaviour
{
	public enum 与七丄丒东丈丗丈丁 : int
	{
		Pose1 = 0,
		Pose2 = 1,
		Pose3 = 2,
		Pose4 = 3,
		Pose5 = 4,
		Pose6 = 5,
		Monster = 6,
	}

	[SerializeField]
	private RoyaleAvatar royaleAvatarCrew; //Field offset: 0x50
	[SerializeField]
	private RoyaleAvatar royaleAvatarMonster; //Field offset: 0x58
	[SerializeField]
	private TransformPair[] pairs; //Field offset: 0x60
	[SerializeField]
	private Renderer[] weaponRenderers; //Field offset: 0x68
	[SerializeField]
	private Material basePlayerMaterial; //Field offset: 0x70
	private Animation 丐丟三丆丗专丅丆七; //Field offset: 0x78
	private RoyaleAvatar 丝丂东下丕不业丙丕; //Field offset: 0x80
	private bool 丛上丌东丕下丟万丗; //Field offset: 0x88
	private ValueTuple<与七丄丒东丈丗丈丁, String>[] 丏丝下世与丛丗业丏; //Field offset: 0x90

	public HFMMatchEndAvatar() { }

	private void 丁丈下丙丒东不丄丟() { }

	internal void 业丆丗丒三丌七万丏(丗丛与丗三丏专丌丂 下三东上丆三丘丟丈, bool 不一下丄丂丗三万丙 = false, bool 三与且且下丏丒万万 = false) { }

	internal void 丟专丘丝七丁与丘且(bool 丗丌丂丈七丒丙业丌) { }

	internal void 丟丙丐丂丟丕世丒丟(与七丄丒东丈丗丈丁 万丈丅丑丙丏丁丗丐) { }

}
