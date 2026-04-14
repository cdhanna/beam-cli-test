using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServG
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServG"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServG>(routePrefix: "")
				.RunForever();
		}
	}
}
