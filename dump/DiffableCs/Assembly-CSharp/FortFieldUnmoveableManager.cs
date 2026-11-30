//Type is in global namespace

internal sealed class FortFieldUnmoveableManager : PGBehaviour
{
	public class FortCraftUnmoveablePlaces
	{
		[SerializeField]
		internal string subcategroyName; //Field offset: 0x10
		[SerializeField]
		internal List<Transform> places; //Field offset: 0x18
		internal List<GameObject> objectsOnPlaces; //Field offset: 0x20

		public FortCraftUnmoveablePlaces() { }

		internal void 业下丅下与丑丒丗丄(GameObject 丆不丙上专丂三专丙) { }

		private int 东丗丆丄且丑丌丘与() { }

	}

	[CompilerGenerated]
	private sealed class 专丟丂丛世上丒丈丗
	{
		public string subcategoryName; //Field offset: 0x10

		public 专丟丂丛世上丒丈丗() { }

		internal bool 丄一下万一丏丘与丙(FortCraftUnmoveablePlaces x) { }

	}

	internal static FortFieldUnmoveableManager 下万丝丛业丁一丕丁; //Field offset: 0x0
	[SerializeField]
	private List<FortCraftUnmoveablePlaces> unmoveablePlaces; //Field offset: 0x50

	public FortFieldUnmoveableManager() { }

	private void Awake() { }

	internal void 丐丕世丏专万丄东与(string 丌丂丗下不丛丆下丕, GameObject 丆不丙上专丂三专丙) { }

}
