using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServY
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServY"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServY>(routePrefix: "")
				.RunForever();
		}
	}
}
