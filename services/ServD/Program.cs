using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServD
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServD"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServD>(routePrefix: "")
				.RunForever();
		}
	}
}
