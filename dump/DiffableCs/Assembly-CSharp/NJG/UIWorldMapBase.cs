namespace NJG;

public abstract class UIWorldMapBase : UIMapBase
{
	private static UIWorldMapBase 丕丘丅且丙一万丞东; //Field offset: 0x0
	public MapTextManager mapTextManager; //Field offset: 0x338
	protected bool 丈丏丕专业丅业丘丙; //Field offset: 0x340
	public NJGMapItem destinationPoint; //Field offset: 0x348

	public static UIWorldMapBase 丟丝上且丙丘七丒三
	{
		 get { } //Length: 454
	}

	protected UIWorldMapBase() { }

	protected virtual void Awake() { }

	public static UIWorldMapBase get_inst() { }

	public void InitInst() { }

	protected virtual void 丌丑丒丑丗丗万丘丏() { }

	protected virtual void 丘七丌丕丞丂且丌专() { }

	protected virtual void 丝且丝丟丌丄万丏丈(NJGMapItem 万丙且丕丑丛丕下下) { }

}
