//Type is in global namespace

public class SlotInfo : 丈世丒与丂上丂丞丛
{
	private 丑丑丗丂丝丗丕三专 _countGift; //Field offset: 0x10
	[HideInInspector]
	public List<GiftCategory> gifts; //Field offset: 0x18
	public GiftInfo gift; //Field offset: 0x20
	[HideInInspector]
	public int index; //Field offset: 0x28
	public bool IsSlotAvailable; //Field offset: 0x2C
	internal bool IsEmpty; //Field offset: 0x2D
	[HideInInspector]
	public int numInScroll; //Field offset: 0x30
	private GiftCategoryType _originalType; //Field offset: 0x34
	[CompilerGenerated]
	private int <PositionInScroll>k__BackingField; //Field offset: 0x38

	public GiftCategory category
	{
		 get { } //Length: 256
	}

	public int CountGift
	{
		 get { } //Length: 29
		 set { } //Length: 12
	}

	public override GiftCategoryType GiftCategoryType
	{
		 get { } //Length: 4
	}

	public bool HasParts
	{
		 get { } //Length: 27
	}

	public override int PositionInScroll
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SlotInfo() { }

	public SlotInfo(SlotInfo 丒丞三丘且丗丕丂七) { }

	public GiftCategory get_category() { }

	public int get_CountGift() { }

	public override GiftCategoryType get_GiftCategoryType() { }

	public bool get_HasParts() { }

	[CompilerGenerated]
	public override int get_PositionInScroll() { }

	public void set_CountGift(int 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void set_PositionInScroll(int 丞丟丙丅下万丒丙七) { }

	public void 丕丂七丐业丌三丅东() { }

	internal void 丕丂七丐业丌三丅东(SlotInfo 专丈一丑下丆不丟丛) { }

	public bool 丘丘丝丈丟丈丄丌丐() { }

	internal void 丞东三丁丕丒丈丗丝(GiftCategoryType 丐丄丈业丆七丆不丕) { }

}
