using Beamable.Server;

namespace Beamable.ServW
{
	public partial class ServW : Microservice
	{
		[ClientCallable]
		public int Add(int a, int b)
		{
			return a + b;
		}
	}
}
