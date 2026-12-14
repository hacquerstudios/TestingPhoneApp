using S1API.PhoneApp;
using UnityEngine;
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

	public class App : PhoneApp
	{
		protected override string AppName => "Template";
		protected override string AppTitle => "Template";
		protected override string IconLabel => "Test";
		protected override string IconFileName => "appicon.png";

		protected override void OnCreated()
		{
			base.OnCreated();

			MelonLogger.Msg("Phone app created");
		}

		protected override void OnCreatedUI(GameObject container)
		{
			MelonLogger.Msg("Phone app opened");
		}
	}
}