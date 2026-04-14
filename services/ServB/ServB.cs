using Beamable.Server;

namespace Beamable.ServB
{
	public partial class ServB : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
