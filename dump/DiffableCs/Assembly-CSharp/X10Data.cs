//Type is in global namespace

public class X10Data
{
	public int BoughtNum; //Field offset: 0x10
	public List<Int32> CoinInappsNotBought; //Field offset: 0x18
	public long DateEnd; //Field offset: 0x20
	public long DateStart; //Field offset: 0x28
	[SerializeField]
	internal string GuiStyle; //Field offset: 0x30
	public List<Int32> GemInappsNotBought; //Field offset: 0x38
	public string Id; //Field offset: 0x40
	public bool IsRunning; //Field offset: 0x48
	public int Period; //Field offset: 0x4C
	public List<X10Rule> Rules; //Field offset: 0x50
	public bool SaughtCoins; //Field offset: 0x58
	public bool SaughtGems; //Field offset: 0x59

	public X10Data() { }

}
