using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServR
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServR"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServR>(routePrefix: "")
				.RunForever();
		}
	}
}
