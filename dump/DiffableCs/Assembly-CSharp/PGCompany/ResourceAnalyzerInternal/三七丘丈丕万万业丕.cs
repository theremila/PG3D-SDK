namespace PGCompany.ResourceAnalyzerInternal;

[JsonObject(MemberSerialization::Fields (2))]
internal class 三七丘丈丕万万业丕
{
	public enum 丌三丞世丂丈不丌专 : int
	{
		None = 0,
		Same = 1,
		New = 2,
	}

	internal long 丙丞丟与丅与丟丝丗; //Field offset: 0x10
	internal string 世丘丙万丞丟七丁丑; //Field offset: 0x18
	internal 丌三丞世丂丈不丌专 七丒世丗丁丅不丏万; //Field offset: 0x20

	internal 三七丘丈丕万万业丕(long 丅丐万下丙丂丁丆业, string 丐下丄丆丏世丁一一, 丌三丞世丂丈不丌专 一一一丞丆丂丂丘丙 = 0) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	public virtual int GetHashCode() { }

}
