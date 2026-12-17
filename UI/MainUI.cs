using UnityEngine;
using UnityEngine.UI;
using S1API.UI;
using S1API.Utils;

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
				"My First Phone App",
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
					"Click Me!",
					panel.transform,
					new Color(0.15f, 0.55f, 0.85f),
					220,
					60,
					22,
					Color.white
				);

			SetPosition(buttonObject, 0, -80, 220, 60);

			// Button callback
			ButtonUtils.AddListener(button, () =>
			{
				status.text = "Button clicked!";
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