using System;
using System.IO;
using System.Reflection;
using MelonLoader;
using S1API.PhoneApp;
using UnityEngine;
using PhoneAppTemplate.UI;

namespace PhoneAppTemplate
{
	public class App : PhoneApp
	{
		protected override string AppName => "Template";
		protected override string AppTitle => "Template";
		protected override string IconLabel => "Ray's Contractors";
		protected override string IconFileName => "appicon.png";
		protected override EOrientation Orientation => EOrientation.Vertical;
		protected override void OnCreated()
		{
			base.OnCreated();

			LoadCustomIcon();
		}

		private void LoadCustomIcon()
		{
			try
			{
				Assembly assembly = typeof(App).Assembly;

				using Stream stream =
					assembly.GetManifestResourceStream(
						"PhoneAppTemplate.Assets.appicon.png"
					);

				if (stream == null)
					throw new FileNotFoundException(
						"Embedded appicon.png not found."
					);

				using MemoryStream memory = new MemoryStream();

				stream.CopyTo(memory);

				byte[] imageData = memory.ToArray();

				Texture2D texture = new Texture2D(2, 2);

				if (!ImageConversion.LoadImage(texture, imageData))
					throw new Exception("Failed to decode PNG.");

				SetIconTexture(texture);

				MelonLogger.Msg("Custom app icon loaded!");
			}
			catch (Exception ex)
			{
				MelonLogger.Error(
					$"Failed to load app icon: {ex}"
				);
			}
		}

		protected override void OnCreatedUI(GameObject container)
		{
			RayRealtyUI.Build(container);
		}
	}
}