namespace PGCompany.BattlePass;

[CreateAssetMenu(fileName = "BPCharacterPositions", menuName = "Rilisoft/SO/BPCharacterPositions")]
internal class BPCharacterPositions : ScriptableObject
{
	public class PositionDescription
	{
		[SerializeField]
		internal string ItemId; //Field offset: 0x10
		[SerializeField]
		internal Vector3 Position; //Field offset: 0x18
		[SerializeField]
		internal Vector3 Rotation; //Field offset: 0x24
		[SerializeField]
		internal Vector3 axisOfRotationOffset; //Field offset: 0x30

		public PositionDescription() { }

	}

	[CompilerGenerated]
	private sealed class 下下丆丙丒万丑丝丕
	{
		public string itemId; //Field offset: 0x10

		public 下下丆丙丒万丑丝丕() { }

		internal bool 丐上丏世丅上上丁丝(PositionDescription s) { }

	}

	private static BPCharacterPositions _instance; //Field offset: 0x0
	[SerializeField]
	private List<PositionDescription> Storage; //Field offset: 0x18

	internal static BPCharacterPositions Instance
	{
		internal get { } //Length: 239
	}

	public BPCharacterPositions() { }

	internal static BPCharacterPositions get_Instance() { }

	internal static PositionDescription 一不丛业丛一丒丛一(string 丂不七丄世万丁丆世) { }

}
