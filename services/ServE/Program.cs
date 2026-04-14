using Beamable.Server;
using System.Threading.Tasks;

namespace Beamable.ServE
{
	public class Program
	{
		/// <summary>
		/// The entry point for the <see cref="ServE"/> service.
		/// </summary>
		public static async Task Main()
		{
			await BeamServer
				.Create()
				.IncludeRoutes<ServE>(routePrefix: "")
				.RunForever();
		}
	}
}
