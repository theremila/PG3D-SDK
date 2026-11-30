namespace Xsolla.GameKeys;

public class DrmItem
{
	public string sku; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public string image; //Field offset: 0x20
	public string link; //Field offset: 0x28
	public string redeem_instruction_link; //Field offset: 0x30
	public int drm_id; //Field offset: 0x38

	public DrmItem() { }

}
