using Beamable.Server;

namespace Beamable.ServZ
{
	public partial class ServZ : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
