using Beamable.Server;

namespace Beamable.ServX
{
	public partial class ServX : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
