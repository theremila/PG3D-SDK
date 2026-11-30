namespace Xsolla.Core;

public class StoreItemLimits
{
	internal class PerUser
	{
		internal class RecurrentSchedule
		{
			public string interval_type; //Field offset: 0x10
			public int reset_next_date; //Field offset: 0x18

			public RecurrentSchedule() { }

		}

		public int available; //Field offset: 0x10
		public int total; //Field offset: 0x14
		public RecurrentSchedule recurrent_schedule; //Field offset: 0x18

		public PerUser() { }

	}

	public PerUser per_user; //Field offset: 0x10

	public StoreItemLimits() { }

}
