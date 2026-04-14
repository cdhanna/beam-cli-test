using Beamable.Server;

namespace Beamable.ServO
{
	public partial class ServO : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
