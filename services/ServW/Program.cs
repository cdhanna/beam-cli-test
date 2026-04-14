using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServW
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServW"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServW>(routePrefix: "")
				.RunForever();
		}
	}
}
