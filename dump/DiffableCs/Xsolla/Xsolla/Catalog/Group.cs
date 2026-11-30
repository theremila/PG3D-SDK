namespace Xsolla.Catalog;

public class Group
{
	public string external_id; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public string description; //Field offset: 0x20
	public string image_url; //Field offset: 0x28
	public int level; //Field offset: 0x30
	public Nullable<Int32> order; //Field offset: 0x34
	public List<Group> children; //Field offset: 0x40
	public string parent_external_id; //Field offset: 0x48

	public Group() { }

}
