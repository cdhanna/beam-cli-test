using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServF
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServF"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServF>(routePrefix: "")
				.RunForever();
		}
	}
}
