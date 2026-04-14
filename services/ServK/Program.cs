using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServK
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServK"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServK>(routePrefix: "")
				.RunForever();
		}
	}
}
