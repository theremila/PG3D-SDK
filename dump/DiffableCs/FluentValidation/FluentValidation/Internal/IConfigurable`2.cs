namespace FluentValidation.Internal;

public interface IConfigurable
{

	public TNext Configure(Action<TConfiguration> configurator) { }

}
