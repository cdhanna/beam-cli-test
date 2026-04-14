using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServL
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServL"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServL>(routePrefix: "")
				.RunForever();
		}
	}
}
