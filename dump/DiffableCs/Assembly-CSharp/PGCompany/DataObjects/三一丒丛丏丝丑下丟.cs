namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::PlayerLimits (266), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 三一丒丛丏丝丑下丟
{
	public sealed class 丂丏丛丗不丌下业丄 : 业丙丕丕丆丆丘一丑
	{
		[JsonProperty(PropertyName = "minPerTeam", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> MinPerTeam; //Field offset: 0x28
		[JsonProperty(PropertyName = "start", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Start; //Field offset: 0x30
		[JsonProperty(PropertyName = "maxWarmUp", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> MaxWarmUp; //Field offset: 0x38
		[JsonProperty(PropertyName = "maps", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Dictionary<String, 业丙丕丕丆丆丘一丑> Maps; //Field offset: 0x40

		public 丂丏丛丗不丌下业丄() { }

	}

	public class 业丙丕丕丆丆丘一丑
	{
		[JsonProperty(PropertyName = "min", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Min; //Field offset: 0x10
		[JsonProperty(PropertyName = "max", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Max; //Field offset: 0x18
		[JsonProperty(PropertyName = "timer", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Single> Timer; //Field offset: 0x20

		public 业丙丕丕丆丆丘一丑() { }

	}

	public sealed class 丟丟丁丁东且丂三丙
	{
		[JsonProperty(PropertyName = "minToStart", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> MinToStart; //Field offset: 0x10
		[JsonProperty(PropertyName = "maxSize", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> MaxSize; //Field offset: 0x18
		[JsonProperty(PropertyName = "fullSize", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> FullSize; //Field offset: 0x20
		[JsonProperty(PropertyName = "siegeRoomMax", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> SiegeRoomMax; //Field offset: 0x28

		public 丟丟丁丁东且丂三丙() { }

	}

	internal const string 丙丙一不丈丁丝丅丁; //Field offset: 0x0
	internal const string 业丟丆东丒丞丗世丙; //Field offset: 0x0
	[JsonProperty("v")]
	internal int Version; //Field offset: 0x10
	[JsonProperty(PropertyName = "modes", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Dictionary<String, 丂丏丛丗不丌下业丄> Modes; //Field offset: 0x18
	[JsonProperty(PropertyName = "squad", NullValueHandling = NullValueHandling::Ignore (1))]
	internal 丟丟丁丁东且丂三丙 Squad; //Field offset: 0x20

	public 三一丒丛丏丝丑下丟() { }

}
