using Beamable.Server;

namespace Beamable.ServK
{
	public partial class ServK : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
