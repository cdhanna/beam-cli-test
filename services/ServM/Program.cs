using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServM
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServM"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServM>(routePrefix: "")
				.RunForever();
		}
	}
}
