namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::PlayerLimits (266), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 丛丝七丛丏丗丄且丛
{
	public class 丅一世丑丈丟上丟丘
	{
		[JsonProperty(PropertyName = "min", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Min; //Field offset: 0x10
		[JsonProperty(PropertyName = "max", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Max; //Field offset: 0x18
		[JsonProperty(PropertyName = "timer", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Single> Timer; //Field offset: 0x20

		public 丅一世丑丈丟上丟丘() { }

	}

	public sealed class 下丑专不丘丗专与且
	{
		[JsonProperty(PropertyName = "minToStart", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> MinToStart; //Field offset: 0x10
		[JsonProperty(PropertyName = "maxSize", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> MaxSize; //Field offset: 0x18
		[JsonProperty(PropertyName = "fullSize", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> FullSize; //Field offset: 0x20
		[JsonProperty(PropertyName = "siegeRoomMax", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> SiegeRoomMax; //Field offset: 0x28

		public 下丑专不丘丗专与且() { }

	}

	public sealed class 丛丝东丙丆丕丛万丅 : 丅一世丑丈丟上丟丘
	{
		[JsonProperty(PropertyName = "minPerTeam", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> MinPerTeam; //Field offset: 0x28
		[JsonProperty(PropertyName = "start", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Start; //Field offset: 0x30
		[JsonProperty(PropertyName = "maxWarmUp", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> MaxWarmUp; //Field offset: 0x38
		[JsonProperty(PropertyName = "maps", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Dictionary<String, 丅一世丑丈丟上丟丘> Maps; //Field offset: 0x40

		public 丛丝东丙丆丕丛万丅() { }

	}

	internal const string 业下丕丗万丙丘丏一; //Field offset: 0x0
	internal const string 丌丈丅一且专一且丁; //Field offset: 0x0
	[JsonProperty("v")]
	internal int Version; //Field offset: 0x10
	[JsonProperty(PropertyName = "modes", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Dictionary<String, 丛丝东丙丆丕丛万丅> Modes; //Field offset: 0x18
	[JsonProperty(PropertyName = "squad", NullValueHandling = NullValueHandling::Ignore (1))]
	internal 下丑专不丘丗专与且 Squad; //Field offset: 0x20

	public 丛丝七丛丏丗丄且丛() { }

}
