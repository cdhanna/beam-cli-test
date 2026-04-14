using Beamable.Server;

namespace Beamable.ServD
{
	public partial class ServD : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
