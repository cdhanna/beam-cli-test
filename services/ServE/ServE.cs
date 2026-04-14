using Beamable.Server;

namespace Beamable.ServE
{
	public partial class ServE : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
