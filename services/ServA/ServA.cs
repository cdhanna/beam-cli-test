using Beamable.Server;

namespace Beamable.ServA
{
	public partial class ServA : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
