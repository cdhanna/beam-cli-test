using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServH
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServH"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServH>(routePrefix: "")
				.RunForever();
		}
	}
}
