//Type is in global namespace

public class WorldTextsForMapContainer : MonoBehaviour
{
	public static WorldTextsForMapContainer instance; //Field offset: 0x0
	[Header("Debug")]
	public bool UpdatePositionsOnMapAtRuntime; //Field offset: 0x20
	[HideInInspector]
	public WorldTextForMap[] worldTexts; //Field offset: 0x28

	public WorldTextsForMapContainer() { }

	private void Awake() { }

	private void OnDestroy() { }

}
