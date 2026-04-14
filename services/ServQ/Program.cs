using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServQ
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServQ"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServQ>(routePrefix: "")
				.RunForever();
		}
	}
}
