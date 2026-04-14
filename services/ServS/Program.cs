using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServS
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServS"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServS>(routePrefix: "")
				.RunForever();
		}
	}
}
