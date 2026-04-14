using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServN
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServN"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServN>(routePrefix: "")
				.RunForever();
		}
	}
}
