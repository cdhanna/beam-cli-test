using Beamable.Server;

namespace Beamable.ServT
{
	public partial class ServT : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
