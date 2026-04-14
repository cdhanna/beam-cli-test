using Beamable.Server;

namespace Beamable.ServR
{
	public partial class ServR : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
