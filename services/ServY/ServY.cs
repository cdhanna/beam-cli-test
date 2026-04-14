using Beamable.Server;

namespace Beamable.ServY
{
	public partial class ServY : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
