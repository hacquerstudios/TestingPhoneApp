using MelonLoader;
[assembly: MelonInfo(
	typeof(MyPhoneApp.MainMod),
	"Template",
	"0.0.1",
	"Hacquer Studios"
)]

[assembly: MelonGame(null, "Schedule I")]

namespace MyPhoneApp
{
	public class MainMod : MelonMod
	{
		public override void OnInitializeMelon()
		{
			LoggerInstance.Msg("MyPhoneApp loaded");

			// App registration goes here
		}
	}


}