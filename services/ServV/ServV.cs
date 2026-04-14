using Beamable.Server;

namespace Beamable.ServV
{
	public partial class ServV : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
