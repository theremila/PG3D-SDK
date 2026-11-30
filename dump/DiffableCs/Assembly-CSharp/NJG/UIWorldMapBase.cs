namespace NJG;

public abstract class UIWorldMapBase : UIMapBase
{
	private static UIWorldMapBase 丐不丂丘丂丝丕丒丆; //Field offset: 0x0
	public MapTextManager mapTextManager; //Field offset: 0x338
	protected bool 丁丛丄万业丌丞丁丆; //Field offset: 0x340
	public NJGMapItem destinationPoint; //Field offset: 0x348

	public static UIWorldMapBase 七与丄丘七上专丂且
	{
		 get { } //Length: 581
	}

	protected UIWorldMapBase() { }

	protected virtual void Awake() { }

	public static UIWorldMapBase get_inst() { }

	public void InitInst() { }

	protected virtual void 不丙丒三丝万丅丁丘() { }

	protected virtual void 与丙下丛丄丏丝丆三(NJGMapItem 世丅丐丆丘业丂丒丂) { }

	protected virtual void 丝丂一世丛三丘丏万() { }

}
