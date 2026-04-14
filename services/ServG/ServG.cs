using Beamable.Server;

namespace Beamable.ServG
{
	public partial class ServG : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
