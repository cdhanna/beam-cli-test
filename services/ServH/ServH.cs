using Beamable.Server;

namespace Beamable.ServH
{
	public partial class ServH : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
