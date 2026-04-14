using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServO
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServO"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServO>(routePrefix: "")
				.RunForever();
		}
	}
}
