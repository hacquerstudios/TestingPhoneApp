using ContractorMod.Blueprints;
using ContractorMod.Geometry;
using MelonLoader;
using S1API.Entities;
using S1API.UI;
using S1API.Utils;
using UnityEngine;
using UnityEngine.UI;
using ContractorMod.Contractors;
using System.Collections.Generic;
namespace PhoneAppTemplate.UI
{
	public static class MainUI
	{
		public static void Build(GameObject container)
		{
			// Background
			var panel = UIFactory.Panel(
				"MainPanel",
				container.transform,
				new Color(0.08f, 0.10f, 0.15f),
				fullAnchor: true
			);
			// Title
			var title = UIFactory.Text(
				"Title",
				"GeometryDiagnostics",
				panel.transform,
				28,
				TextAnchor.MiddleCenter
			);

			SetPosition(title.gameObject, 0, 170, 600, 60);

			// Status text
			var status = UIFactory.Text(
				"Status",
				"Welcome to my app!",
				panel.transform,
				20,
				TextAnchor.MiddleCenter
			);

			SetPosition(status.gameObject, 0, 40, 500, 50);

			// Button
			var (buttonObject, button, label) =
				UIFactory.RoundedButtonWithLabel(
					"TestButton",
					"Import Test Bluprint",
					panel.transform,
					new Color(0.15f, 0.55f, 0.85f),
					220,
					60,
					22,
					Color.white
				);

			SetPosition(
	buttonObject,
	0, -40, 250, 60
);
			// Button callback

			ButtonUtils.AddListener(button, () =>
			{
				const string testHash =
					"MwH1YfQBgLgRmAGgKwsVRBOYBuBiB2NDbPJTYrXfOOS0mpVE6gNkQCZVnE4OAOfjiIdeUHMG5ico9nHFwiqOABYZorrzW1eROOwwqVUIfy2ckhqNZmHOajYmDjZTqCBBA";

				try
				{
					status.text = "Importing blueprint...";

					BlueprintData blueprint =
						BlueprintHashImporter.Import(testHash, "Imported Barn Test");

					MelonLoader.MelonLogger.Msg(
						$"[Import Test] Property: {blueprint.PropertyId}"
					);

					MelonLoader.MelonLogger.Msg(
						$"[Import Test] Furniture: {blueprint.Furniture.Count}"
					);

					// Validate before writing the test file.
					if (blueprint.PropertyId != "barn" ||
						blueprint.Furniture.Count != 16)
					{
						throw new System.InvalidOperationException(
							"Imported data does not match the test blueprint."
						);
					}

					BlueprintManager.Save(blueprint);

					status.text = "Imported 16 objects successfully!";

					MelonLoader.MelonLogger.Msg(
						$"[Import Test] Saved blueprint: {blueprint.Id}"
					);
				}
				catch (System.Exception ex)
				{
					status.text = "Import failed. Check Latest.log.";

					MelonLoader.MelonLogger.Error(
						$"[Import Test] {ex}"
					);
				}
			});
			// =====================================
			// CAPTURE POSITION
			// =====================================

			// Position and rotation display
			var coordinateText = UIFactory.Text(
				"CoordinateDisplay",
				"Position: Not captured\nRotation: Not captured",
				panel.transform,
				18,
				TextAnchor.MiddleCenter
			);

			SetPosition(
				coordinateText.gameObject,
				0, -225, 650, 80
			);

			// Capture button
			var (captureObject, captureButton, captureLabel) =
				UIFactory.RoundedButtonWithLabel(
					"CapturePosition",
					"Capture Position",
					panel.transform,
					new Color(0.20f, 0.60f, 0.85f),
					250,
					60,
					20,
					Color.white
				);

			// Place below the import button
			SetPosition(
				captureObject,
				0, -130, 250, 60
			);

			// Click event
			ButtonUtils.AddListener(captureButton, () =>
			{
				var player = Player.Local;

				if (player == null || player.Transform == null)
				{
					coordinateText.text = "Player unavailable!";
					return;
				}

				Vector3 pos = player.Position;
				Vector3 rot = player.Transform.eulerAngles;

				coordinateText.text =
					$"Position: X={pos.x:F3} Y={pos.y:F3} Z={pos.z:F3}\n" +
					$"Rotation: X={rot.x:F2} Y={rot.y:F2} Z={rot.z:F2}";

				MelonLogger.Msg(
					$"[Spawn Finder] {coordinateText.text}"
				);
			});
			
		}

		private static void SetPosition(
			GameObject obj,
			float x,
			float y,
			float width,
			float height)
		{
			var rect = obj.GetComponent<RectTransform>();

			rect.anchorMin = new Vector2(0.5f, 0.5f);
			rect.anchorMax = new Vector2(0.5f, 0.5f);

			rect.sizeDelta = new Vector2(width, height);
			rect.anchoredPosition = new Vector2(x, y);
		}
	}
}