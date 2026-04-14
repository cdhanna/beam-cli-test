using Beamable.Server;

namespace Beamable.ServQ
{
	public partial class ServQ : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
