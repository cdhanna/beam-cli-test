using Beamable.Server;

namespace Beamable.ServJ
{
	public partial class ServJ : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
