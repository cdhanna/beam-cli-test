using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServZ
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServZ"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServZ>(routePrefix: "")
				.RunForever();
		}
	}
}
