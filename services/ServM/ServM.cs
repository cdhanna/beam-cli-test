using Beamable.Server;

namespace Beamable.ServM
{
	public partial class ServM : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
