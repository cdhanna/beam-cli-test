using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServC
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServC"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServC>(routePrefix: "")
				.RunForever();
		}
	}
}
