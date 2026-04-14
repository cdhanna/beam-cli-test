using Beamable.Server;

namespace Beamable.Server
{
	/// <summary>
	/// This class represents the existence of the StoreA database.
	/// Use it for type safe access to the database.
	/// <code>
	/// var db = await Storage.GetDatabase&lt;StoreA&gt;();
	/// </code>
	/// </summary>
	[StorageObject("StoreA")]
	public class StoreA : MongoStorageObject
	{
		
	}
}
