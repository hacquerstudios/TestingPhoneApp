using MelonLoader;
using S1API.PhoneApp;
using UnityEngine;

namespace PhoneAppTemplate
{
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
