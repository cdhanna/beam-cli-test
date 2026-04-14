using Beamable.Server;

namespace Beamable.ServN
{
	public partial class ServN : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
