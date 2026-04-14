using Beamable.Server;

namespace Beamable.ServI
{
	public partial class ServI : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
