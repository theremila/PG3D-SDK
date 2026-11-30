namespace HuaweiMobileServices.CloudDB;

public class CloudDBZoneQuery : JavaObjectWrapper
{
	internal class CloudDBZoneQueryPolicy : JavaObjectWrapper
	{
		private static AndroidJavaClass sJavaClass; //Field offset: 0x0

		public static CloudDBZoneQueryPolicy CLOUDDBZONE_CLOUD_CACHE
		{
			 get { } //Length: 117
		}

		public static CloudDBZoneQueryPolicy CLOUDDBZONE_DEFAULT
		{
			 get { } //Length: 117
		}

		public static CloudDBZoneQueryPolicy CLOUDDBZONE_LOCAL_ONLY
		{
			 get { } //Length: 117
		}

		private static CloudDBZoneQueryPolicy() { }

		public CloudDBZoneQueryPolicy(AndroidJavaObject javaObject) { }

		public CloudDBZoneQueryPolicy() { }

		public static CloudDBZoneQueryPolicy get_CLOUDDBZONE_CLOUD_CACHE() { }

		public static CloudDBZoneQueryPolicy get_CLOUDDBZONE_DEFAULT() { }

		public static CloudDBZoneQueryPolicy get_CLOUDDBZONE_LOCAL_ONLY() { }

	}

	private static AndroidJavaClass sJavaClass; //Field offset: 0x0

	private static CloudDBZoneQuery() { }

	public CloudDBZoneQuery(AndroidJavaObject javaObject) { }

	public CloudDBZoneQuery() { }

	public CloudDBZoneQuery BeginsWith(string fieldName, string value) { }

	public CloudDBZoneQuery BeginsWith(string fieldName, Text value) { }

	public CloudDBZoneQuery Contains(string fieldName, string value) { }

	public CloudDBZoneQuery Contains(string fieldName, Text value) { }

	public CloudDBZoneQuery EndAt(AndroidJavaObject queryObject) { }

	public CloudDBZoneQuery EndBefore(AndroidJavaObject queryObject) { }

	public CloudDBZoneQuery EndsWith(string fieldName, Text value) { }

	public CloudDBZoneQuery EndsWith(string fieldName, string value) { }

	public CloudDBZoneQuery EqualTo(string fieldName, Text value) { }

	public CloudDBZoneQuery EqualTo(string fieldName, long value) { }

	public CloudDBZoneQuery EqualTo(string fieldName, string value) { }

	public CloudDBZoneQuery EqualTo(string fieldName, int value) { }

	public CloudDBZoneQuery EqualTo(string fieldName, float value) { }

	public CloudDBZoneQuery EqualTo(string fieldName, double value) { }

	public CloudDBZoneQuery EqualTo(string fieldName, byte value) { }

	public CloudDBZoneQuery EqualTo(string fieldName, short value) { }

	public CloudDBZoneQuery EqualTo(string fieldName, bool value) { }

	public CloudDBZoneQuery EqualTo(string fieldName, Date value) { }

	public CloudDBZoneQuery GreaterThan(string fieldName, double value) { }

	public CloudDBZoneQuery GreaterThan(string fieldName, Date value) { }

	public CloudDBZoneQuery GreaterThan(string fieldName, string value) { }

	public CloudDBZoneQuery GreaterThan(string fieldName, float value) { }

	public CloudDBZoneQuery GreaterThan(string fieldName, Text value) { }

	public CloudDBZoneQuery GreaterThan(string fieldName, byte value) { }

	public CloudDBZoneQuery GreaterThan(string fieldName, long value) { }

	public CloudDBZoneQuery GreaterThan(string fieldName, short value) { }

	public CloudDBZoneQuery GreaterThan(string fieldName, int value) { }

	public CloudDBZoneQuery GreaterThanOrEqualTo(string fieldName, short value) { }

	public CloudDBZoneQuery GreaterThanOrEqualTo(string fieldName, byte value) { }

	public CloudDBZoneQuery GreaterThanOrEqualTo(string fieldName, Date value) { }

	public CloudDBZoneQuery GreaterThanOrEqualTo(string fieldName, string value) { }

	public CloudDBZoneQuery GreaterThanOrEqualTo(string fieldName, float value) { }

	public CloudDBZoneQuery GreaterThanOrEqualTo(string fieldName, Text value) { }

	public CloudDBZoneQuery GreaterThanOrEqualTo(string fieldName, double value) { }

	public CloudDBZoneQuery GreaterThanOrEqualTo(string fieldName, long value) { }

	public CloudDBZoneQuery GreaterThanOrEqualTo(string fieldName, int value) { }

	public CloudDBZoneQuery In(string fieldName, Double[] value) { }

	public CloudDBZoneQuery In(string fieldName, Int16[] value) { }

	public CloudDBZoneQuery In(string fieldName, Text[] value) { }

	public CloudDBZoneQuery In(string fieldName, Date[] value) { }

	public CloudDBZoneQuery In(string fieldName, Byte[] value) { }

	public CloudDBZoneQuery In(string fieldName, Int32[] value) { }

	public CloudDBZoneQuery In(string fieldName, Int64[] value) { }

	public CloudDBZoneQuery In(string fieldName, Single[] value) { }

	public CloudDBZoneQuery In(string fieldName, String[] value) { }

	public CloudDBZoneQuery IsNotNull(string fieldName) { }

	public CloudDBZoneQuery IsNull(string fieldName) { }

	public CloudDBZoneQuery LessThan(string fieldName, float value) { }

	public CloudDBZoneQuery LessThan(string fieldName, double value) { }

	public CloudDBZoneQuery LessThan(string fieldName, byte value) { }

	public CloudDBZoneQuery LessThan(string fieldName, short value) { }

	public CloudDBZoneQuery LessThan(string fieldName, string value) { }

	public CloudDBZoneQuery LessThan(string fieldName, Text value) { }

	public CloudDBZoneQuery LessThan(string fieldName, Date value) { }

	public CloudDBZoneQuery LessThan(string fieldName, int value) { }

	public CloudDBZoneQuery LessThan(string fieldName, long value) { }

	public CloudDBZoneQuery LessThanOrEqualTo(string fieldName, long value) { }

	public CloudDBZoneQuery LessThanOrEqualTo(string fieldName, double value) { }

	public CloudDBZoneQuery LessThanOrEqualTo(string fieldName, short value) { }

	public CloudDBZoneQuery LessThanOrEqualTo(string fieldName, byte value) { }

	public CloudDBZoneQuery LessThanOrEqualTo(string fieldName, Date value) { }

	public CloudDBZoneQuery LessThanOrEqualTo(string fieldName, string value) { }

	public CloudDBZoneQuery LessThanOrEqualTo(string fieldName, float value) { }

	public CloudDBZoneQuery LessThanOrEqualTo(string fieldName, Text value) { }

	public CloudDBZoneQuery LessThanOrEqualTo(string fieldName, int value) { }

	public CloudDBZoneQuery Limit(int count) { }

	public CloudDBZoneQuery Limit(int count, int offset) { }

	public CloudDBZoneQuery NotEqualTo(string fieldName, double value) { }

	public CloudDBZoneQuery NotEqualTo(string fieldName, long value) { }

	public CloudDBZoneQuery NotEqualTo(string fieldName, float value) { }

	public CloudDBZoneQuery NotEqualTo(string fieldName, Date value) { }

	public CloudDBZoneQuery NotEqualTo(string fieldName, short value) { }

	public CloudDBZoneQuery NotEqualTo(string fieldName, byte value) { }

	public CloudDBZoneQuery NotEqualTo(string fieldName, Text value) { }

	public CloudDBZoneQuery NotEqualTo(string fieldName, bool value) { }

	public CloudDBZoneQuery NotEqualTo(string fieldName, string value) { }

	public CloudDBZoneQuery NotEqualTo(string fieldName, int value) { }

	public CloudDBZoneQuery OrderByAsc(string fieldName) { }

	public CloudDBZoneQuery OrderByDesc(string fieldName) { }

	public CloudDBZoneQuery StartAfter(AndroidJavaObject queryObject) { }

	public CloudDBZoneQuery StartAt(AndroidJavaObject queryObject) { }

	public static CloudDBZoneQuery Where(AndroidJavaClass entityClass) { }

}
