using Beamable.Server;

namespace Beamable.ServU
{
	public partial class ServU : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
