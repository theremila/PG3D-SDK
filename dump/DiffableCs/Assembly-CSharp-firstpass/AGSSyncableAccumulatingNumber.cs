//Type is in global namespace

[Obfuscation(Exclude = True)]
public class AGSSyncableAccumulatingNumber : AGSSyncable
{

	public AGSSyncableAccumulatingNumber(AmazonJavaWrapper javaObject) { }

	public double AsDouble() { }

	public int AsInt() { }

	public long AsLong() { }

	public string AsString() { }

	public void Decrement(long delta) { }

	public void Decrement(double delta) { }

	public void Decrement(int delta) { }

	public void Decrement(string delta) { }

	public void Increment(long delta) { }

	public void Increment(double delta) { }

	public void Increment(int delta) { }

	public void Increment(string delta) { }

}
