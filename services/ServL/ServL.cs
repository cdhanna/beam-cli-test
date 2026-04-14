using Beamable.Server;

namespace Beamable.ServL
{
	public partial class ServL : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
