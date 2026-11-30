namespace HuaweiMobileServices.Location;

public interface ILocationCallback
{

	public void OnLocationAvailability(LocationAvailability availability) { }

	public void OnLocationResult(LocationResult result) { }

}
