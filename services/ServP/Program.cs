using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServP
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServP"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServP>(routePrefix: "")
				.RunForever();
		}
	}
}
