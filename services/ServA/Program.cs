using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServA
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServA"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServA>(routePrefix: "")
				.RunForever();
		}
	}
}
