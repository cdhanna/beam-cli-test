using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServU
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServU"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServU>(routePrefix: "")
				.RunForever();
		}
	}
}
