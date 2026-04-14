using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServV
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServV"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServV>(routePrefix: "")
				.RunForever();
		}
	}
}
