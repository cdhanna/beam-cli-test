using Beamable.Server;

namespace Beamable.ServP
{
	public partial class ServP : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
