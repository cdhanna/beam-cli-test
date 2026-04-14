using Beamable.Server;

namespace Beamable.ServC
{
	public partial class ServC : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
