using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServX
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServX"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServX>(routePrefix: "")
				.RunForever();
		}
	}
}
