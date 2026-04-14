using Beamable.Server;

namespace Beamable.ServF
{
	public partial class ServF : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
