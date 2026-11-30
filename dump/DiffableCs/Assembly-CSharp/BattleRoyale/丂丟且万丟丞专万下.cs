namespace BattleRoyale;

internal sealed class 丂丟且万丟丞专万下
{
	public enum 丅丙不一与丐丗丈丕 : byte
	{
		Weapon = 0,
		Gadget = 1,
		Ammo = 2,
		Armor = 3,
		MedKit = 4,
	}

	public enum 丅丛丗且丙一丆丐丒 : byte
	{
		Rare = 0,
		Epic = 1,
		Legendary = 2,
		Mythic = 3,
	}

	public struct 丝丛三七专与丈丕丗
	{
		internal readonly int 丐丗丑一丘丈丐三丛; //Field offset: 0x0
		internal readonly 丅丛丗且丙一丆丐丒 丟不世丕丗七丟丘丕; //Field offset: 0x4

		public 丝丛三七专与丈丕丗(int 丐丗丑一丘丈丐三丛, 丅丛丗且丙一丆丐丒 丟不世丕丗七丟丘丕) { }

	}

	public struct 丞丘丑与专下业东三
	{
		internal readonly int 丐丗丑一丘丈丐三丛; //Field offset: 0x0
		internal readonly 丅丙不一与丐丗丈丕[] 一丘丛与不一丗上丅; //Field offset: 0x8

		public 丞丘丑与专下业东三(int 丐丗丑一丘丈丐三丛, 丅丙不一与丐丗丈丕[] 一丘丛与不一丗上丅) { }

	}

	private readonly Dictionary<丆丝世一丈丐万丏丗, 丞丘丑与专下业东三[]> 世丒丌专丐与丗上丛; //Field offset: 0x10
	private readonly Dictionary<丆丝世一丈丐万丏丗, 丝丛三七专与丈丕丗[]> 丟丏丏丄丁下丄世丁; //Field offset: 0x18
	private readonly Dictionary<丅丛丗且丙一丆丐丒, String[]> 一丞丕且业丙丆七丐; //Field offset: 0x20
	private readonly Dictionary<丅丛丗且丙一丆丐丒, Int32[]> 上丟东下丙专丙东不; //Field offset: 0x28

	public 丂丟且万丟丞专万下() { }

	internal void 丂丂与丒万专一丆与() { }

	internal String[] 丈且丏不丆丕丘丟且(丅丛丗且丙一丆丐丒 丟不世丕丗七丟丘丕) { }

	internal 丝丛三七专与丈丕丗[] 丌世丛丗万上丈丏三(丆丝世一丈丐万丏丗 丅丄东且丈丗专业丗) { }

	internal Int32[] 与下丞不专丟丏丆东() { }

	internal 丞丘丑与专下业东三[] 丞丂不丁丕丐丈丆丐(丆丝世一丈丐万丏丗 丅丄东且丈丗专业丗) { }

}
