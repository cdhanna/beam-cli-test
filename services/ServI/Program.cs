using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServI
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServI"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServI>(routePrefix: "")
				.RunForever();
		}
	}
}
