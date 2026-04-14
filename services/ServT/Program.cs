using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServT
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServT"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServT>(routePrefix: "")
				.RunForever();
		}
	}
}
