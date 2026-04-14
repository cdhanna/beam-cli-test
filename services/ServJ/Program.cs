using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServJ
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServJ"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServJ>(routePrefix: "")
				.RunForever();
		}
	}
}
