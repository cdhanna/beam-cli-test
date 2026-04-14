using Beamable.Server;

namespace Beamable.ServS
{
	public partial class ServS : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
