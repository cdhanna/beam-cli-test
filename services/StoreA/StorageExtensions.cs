using Beamable.Common;
using MongoDB.Driver;

namespace Beamable.Server
{
	public static class StoreAExtension
	{
		/// <summary>
		/// Get an authenticated MongoDB instance for StoreA
		/// </summary>
		/// <returns></returns>
		public static Promise<IMongoDatabase> StoreADatabase(
			this IStorageObjectConnectionProvider provider)
			=> provider.GetDatabase<StoreA>();

		/// <summary>
		/// Gets a MongoDB collection from StoreA by the requested name, and uses the given mapping class.
		/// If you don't want to pass in a name, consider using <see cref="StoreACollection{TCollection}()"/>
		/// </summary>
		/// <param name="name">The name of the collection</param>
		/// <typeparam name="TCollection">The type of the mapping class</typeparam>
		/// <returns>When the promise completes, you'll have an authorized collection</returns>
		public static Promise<IMongoCollection<TCollection>> StoreACollection<TCollection>(
			this IStorageObjectConnectionProvider provider, string name)
			where TCollection : StorageDocument
			=> provider.GetCollection<StoreA, TCollection>(name);

		/// <summary>
		/// Gets a MongoDB collection from StoreA by the requested name, and uses the given mapping class.
		/// If you want to control the collection name separate from the class name, consider using <see cref="StoreACollection{TCollection}(string)"/>
		/// </summary>
		/// <param name="name">The name of the collection</param>
		/// <typeparam name="TCollection">The type of the mapping class</typeparam>
		/// <returns>When the promise completes, you'll have an authorized collection</returns>
		public static Promise<IMongoCollection<TCollection>> StoreACollection<TCollection>(
			this IStorageObjectConnectionProvider provider)
			where TCollection : StorageDocument
			=> provider.GetCollection<StoreA, TCollection>();
	}
}
