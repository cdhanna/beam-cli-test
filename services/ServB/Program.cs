using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServB
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServB"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServB>(routePrefix: "")
				.RunForever();
		}
	}
}
