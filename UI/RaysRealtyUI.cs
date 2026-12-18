using System;
using System.Collections.Generic;
using ContractorMod.Blueprints;
using ContractorMod.Contractors;
using MelonLoader;
using S1API.UI;
using S1API.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace PhoneAppTemplate.UI
{
	public static class RayRealtyUI
	{
		private static readonly Color Background = new Color(0.085f, 0.10f, 0.13f);
		private static readonly Color Orange = new Color(1f, 0.47f, 0.12f);
		private static readonly Color CardColor = new Color(0.16f, 0.19f, 0.23f);
		private static readonly Color ButtonColor = new Color(0.23f, 0.27f, 0.32f);
		private static readonly Color SecondaryText = new Color(0.71f, 0.76f, 0.80f);
		private static Sprite roundedSprite;

		public static void Build(GameObject container)
		{
			EnsureRoundedSprite();

			var root = UIFactory.Panel("RayRealtyRoot", container.transform, Background, fullAnchor: true);

			// HOME
			var header = CreateCard("Header", root.transform, Orange, 0.06f, 0.82f, 0.94f, 0.95f);
			var title = UIFactory.Text("Title", "RAY'S REALTY", header.transform, 36, TextAnchor.MiddleCenter);
			title.fontStyle = FontStyle.Bold;
			title.color = Background;
			Fill(title.gameObject);

			var subtitle = UIFactory.Text("Subtitle", "PROPERTY & CONTRACTOR SERVICES", root.transform, 20, TextAnchor.MiddleCenter);
			subtitle.color = SecondaryText;
			SetArea(subtitle.gameObject, 0.06f, 0.758f, 0.94f, 0.81f);
			// REQUEST CONTRACTOR
			var (requestGO, requestButton, requestLabel) =
				UIFactory.RoundedButtonWithLabel(
					"RequestContractor",
					"REQUEST CONTRACTOR",
					root.transform,
					Orange,
					260, 65, 22,
					Color.black
				);

			SetArea(requestGO, 0.07f, 0.565f, 0.93f, 0.748f);
			ApplyRoundedButtonStyle(requestGO, requestButton, Orange);

			var services = UIFactory.Text("Services", "BLUEPRINT SERVICES", root.transform, 21, TextAnchor.MiddleLeft);
			services.color = SecondaryText;
			SetArea(services.gameObject, 0.09f, 0.508f, 0.91f, 0.555f);

			var (importGO, importButton, _) = UIFactory.RoundedButtonWithLabel(
				"ImportHash", "IMPORT BLUEPRINT HASH", root.transform,
				ButtonColor, 260, 56, 22, Color.white);
			SetArea(importGO, 0.08f, 0.397f, 0.92f, 0.495f);
			ApplyRoundedButtonStyle(importGO, importButton, ButtonColor);

			var (selectGO, selectButton, _) = UIFactory.RoundedButtonWithLabel(
				"SelectBlueprint", "SELECT BLUEPRINT", root.transform,
				Orange, 260, 56, 23, Color.black);
			SetArea(selectGO, 0.08f, 0.280f, 0.92f, 0.378f);
			ApplyRoundedButtonStyle(selectGO, selectButton, Orange);

			var statusCard = CreateCard("StatusCard", root.transform, CardColor, 0.07f, 0.092f, 0.93f, 0.255f);
			var statusHeading = UIFactory.Text("StatusHeading", "CONTRACTOR STATUS", statusCard.transform, 21, TextAnchor.MiddleCenter);
			statusHeading.color = Orange;
			statusHeading.fontStyle = FontStyle.Bold;
			SetArea(statusHeading.gameObject, 0.05f, 0.63f, 0.95f, 0.98f);
			var statusMessage = UIFactory.Text("StatusMessage", "No blueprint selected", statusCard.transform, 22, TextAnchor.MiddleCenter);
			SetArea(statusMessage.gameObject, 0.06f, 0.05f, 0.94f, 0.64f);

			var footer = UIFactory.Text("Footer", "RAY'S REALTY", root.transform, 17, TextAnchor.MiddleCenter);
			footer.color = SecondaryText;
			SetArea(footer.gameObject, 0.06f, 0.015f, 0.94f, 0.075f);

			// IMPORT SCREEN
			var importPage = UIFactory.Panel("ImportPage", root.transform, Background, fullAnchor: true);
			MakeBlocking(importPage);
			var importTitle = UIFactory.Text("ImportTitle", "IMPORT BLUEPRINT", importPage.transform, 31, TextAnchor.MiddleCenter);
			importTitle.color = Orange;
			SetArea(importTitle.gameObject, 0.07f, 0.82f, 0.93f, 0.92f);
			var instructions = UIFactory.Text("Instructions", "Paste a full Schedule1 Tools blueprint hash", importPage.transform, 21, TextAnchor.MiddleCenter);
			instructions.color = SecondaryText;
			SetArea(instructions.gameObject, 0.07f, 0.72f, 0.93f, 0.80f);

			var inputCard = CreateCard("HashInputCard", importPage.transform, CardColor, 0.07f, 0.39f, 0.93f, 0.69f);
			MakeBlocking(inputCard);
			var input = inputCard.AddComponent<InputField>();
			input.targetGraphic = inputCard.GetComponent<Image>();
			input.characterLimit = 65536;
			input.lineType = InputField.LineType.MultiLineNewline;
			var inputText = UIFactory.Text("InputText", "", inputCard.transform, 21, TextAnchor.UpperLeft);
			inputText.color = Color.white;
			inputText.supportRichText = false;
			inputText.horizontalOverflow = HorizontalWrapMode.Wrap;
			SetArea(inputText.gameObject, 0.055f, 0.06f, 0.945f, 0.94f);
			var placeholder = UIFactory.Text("Placeholder", "Paste hash here...", inputCard.transform, 21, TextAnchor.UpperLeft);
			placeholder.color = SecondaryText;
			SetArea(placeholder.gameObject, 0.055f, 0.06f, 0.945f, 0.94f);
			input.textComponent = inputText;
			input.placeholder = placeholder;
			input.text = "";

			var importStatus = UIFactory.Text("ImportStatus", "", importPage.transform, 19, TextAnchor.MiddleCenter);
			importStatus.color = Color.white;
			SetArea(importStatus.gameObject, 0.07f, 0.29f, 0.93f, 0.38f);
			var (confirmGO, confirmButton, _) = UIFactory.RoundedButtonWithLabel(
				"ConfirmImport", "IMPORT", importPage.transform, Orange, 235, 50, 23, Color.black);
			SetArea(confirmGO, 0.12f, 0.17f, 0.88f, 0.26f);
			ApplyRoundedButtonStyle(confirmGO, confirmButton, Orange);
			var (importBackGO, importBackButton, _) = UIFactory.RoundedButtonWithLabel(
				"ImportBack", "BACK", importPage.transform, ButtonColor, 235, 48, 22, Color.white);
			SetArea(importBackGO, 0.12f, 0.05f, 0.88f, 0.14f);
			ApplyRoundedButtonStyle(importBackGO, importBackButton, ButtonColor);

			// BLUEPRINT LIBRARY SCREEN
			var libraryPage = UIFactory.Panel("LibraryPage", root.transform, Background, fullAnchor: true);
			MakeBlocking(libraryPage);
			var libraryTitle = UIFactory.Text("LibraryTitle", "YOUR BLUEPRINTS", libraryPage.transform, 31, TextAnchor.MiddleCenter);
			libraryTitle.color = Orange;
			SetArea(libraryTitle.gameObject, 0.07f, 0.85f, 0.93f, 0.94f);
			var libraryStatus = UIFactory.Text("LibraryStatus", "", libraryPage.transform, 19, TextAnchor.MiddleCenter);
			libraryStatus.color = SecondaryText;
			SetArea(libraryStatus.gameObject, 0.07f, 0.77f, 0.93f, 0.84f);

			const int pageSize = 5;
			var rows = new GameObject[pageSize];
			var rowButtons = new Button[pageSize];
			var rowLabels = new Text[pageSize];
			for (int i = 0; i < pageSize; i++)
			{
				var (rowGO, rowButton, rowLabel) = UIFactory.RoundedButtonWithLabel(
					"BlueprintRow" + i, "", libraryPage.transform, CardColor, 260, 50, 20, Color.white);
				float top = 0.745f - i * 0.108f;
				SetArea(rowGO, 0.07f, top - 0.09f, 0.93f, top);
				ApplyRoundedButtonStyle(rowGO, rowButton, CardColor);
				rows[i] = rowGO;
				rowButtons[i] = rowButton;
				rowLabels[i] = rowLabel;
			}

			var (prevGO, prevButton, _) = UIFactory.RoundedButtonWithLabel(
				"PreviousPage", "PREVIOUS", libraryPage.transform, ButtonColor, 112, 42, 19, Color.white);
			SetArea(prevGO, 0.07f, 0.105f, 0.46f, 0.182f);
			ApplyRoundedButtonStyle(prevGO, prevButton, ButtonColor);
			var (nextGO, nextButton, _) = UIFactory.RoundedButtonWithLabel(
				"NextPage", "NEXT", libraryPage.transform, ButtonColor, 112, 42, 19, Color.white);
			SetArea(nextGO, 0.54f, 0.105f, 0.93f, 0.182f);
			ApplyRoundedButtonStyle(nextGO, nextButton, ButtonColor);
			var (libraryBackGO, libraryBackButton, _) = UIFactory.RoundedButtonWithLabel(
				"LibraryBack", "BACK", libraryPage.transform, ButtonColor, 235, 42, 21, Color.white);
			SetArea(libraryBackGO, 0.12f, 0.02f, 0.88f, 0.092f);
			ApplyRoundedButtonStyle(libraryBackGO, libraryBackButton, ButtonColor);

			List<BlueprintData> library = new List<BlueprintData>();
			int pageIndex = 0;
			Action refreshLibrary = () => { };
			refreshLibrary = () =>
			{
				int pages = Mathf.Max(1, (library.Count + pageSize - 1) / pageSize);
				pageIndex = Mathf.Clamp(pageIndex, 0, pages - 1);
				libraryStatus.text = $"{library.Count} blueprints | Page {pageIndex + 1}/{pages}";
				for (int i = 0; i < pageSize; i++)
				{
					int itemIndex = pageIndex * pageSize + i;
					bool exists = itemIndex < library.Count;
					rows[i].SetActive(exists);
					if (exists)
					{
						BlueprintData bp = library[itemIndex];
						rowLabels[i].text = $"{bp.Name}  |  {bp.PropertyId}";
					}
				}
				prevButton.interactable = pageIndex > 0;
				nextButton.interactable = pageIndex < pages - 1;
			};

			ButtonUtils.AddListener(importButton, () =>
			{
				libraryPage.SetActive(false);
				importStatus.text = "";
				importPage.SetActive(true);
			});
			ButtonUtils.AddListener(importBackButton, () => importPage.SetActive(false));
			ButtonUtils.AddListener(confirmButton, () =>
			{
				string hash = input.text == null ? "" : input.text.Trim();
				if (hash.Length == 0)
				{
					importStatus.text = "Paste a blueprint hash first.";
					return;
				}
				try
				{
					BlueprintData bp = BlueprintHashImporter.Import(hash, "Imported Blueprint");
					if (bp.Furniture == null || bp.Furniture.Count == 0)
					{
						importStatus.text = "No furniture found in hash.";
						return;
					}
					BlueprintManager.Save(bp);
					importStatus.text = $"Imported {bp.Furniture.Count} items!";
					MelonLogger.Msg($"[Ray's Realty] Imported {bp.Id}");
				}
				catch (Exception ex)
				{
					importStatus.text = "Import failed. Check Latest.log.";
					MelonLogger.Error($"[Ray's Realty] {ex}");
				}
			});

			ButtonUtils.AddListener(selectButton, () =>
			{
				try
				{
					library = BlueprintManager.GetAll();
					library.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
					pageIndex = 0;
					refreshLibrary();
					importPage.SetActive(false);
					libraryPage.SetActive(true);
				}
				catch (Exception ex)
				{
					statusMessage.text = "Could not load blueprints.";
					MelonLogger.Error($"[Ray's Realty] {ex}");
				}
			});

			for (int i = 0; i < pageSize; i++)
			{
				int row = i;
				ButtonUtils.AddListener(rowButtons[i], () =>
				{
					int index = pageIndex * pageSize + row;
					if (index < 0 || index >= library.Count)
						return;
					BlueprintData bp = library[index];
					ContractorManager.SelectBlueprint(bp.Id);
					if (ContractorManager.SelectedBlueprint == null || ContractorManager.SelectedBlueprint.Id != bp.Id)
					{
						libraryStatus.text = "Selection failed.";
						return;
					}
					statusMessage.text = $"Selected: {bp.Name}\nTalk to Freddie for a quote.";
					MelonLogger.Msg($"[Ray's Realty] Selected '{bp.Name}'");
					libraryPage.SetActive(false);
				});
			}

			ButtonUtils.AddListener(prevButton, () => { pageIndex--; refreshLibrary(); });
			ButtonUtils.AddListener(nextButton, () => { pageIndex++; refreshLibrary(); });
			ButtonUtils.AddListener(libraryBackButton, () => libraryPage.SetActive(false));
			SetupContractorRequest(
	root,
	requestButton,
	statusMessage
);
			// The app opens to Home. No hidden UI receives clicks.
			importPage.SetActive(false);
			libraryPage.SetActive(false);
		}

		private static void MakeBlocking(GameObject obj)
		{
			Image image = obj.GetComponent<Image>();
			if (image != null) image.raycastTarget = true;
		}

		private static GameObject CreateCard(
			string name, Transform parent, Color color,
			float xMin, float yMin, float xMax, float yMax)
		{
			var card = UIFactory.Panel(name, parent, color);
			Image image = card.GetComponent<Image>();
			if (image != null)
			{
				image.sprite = roundedSprite;
				image.type = Image.Type.Sliced;
				image.color = color;
				image.raycastTarget = false;
			}
			SetArea(card, xMin, yMin, xMax, yMax);
			return card;
		}

		private static void ApplyRoundedButtonStyle(GameObject root, Button button, Color color)
		{
			Image rootImage = root.GetComponent<Image>();
			if (rootImage != null)
			{
				rootImage.sprite = roundedSprite;
				rootImage.type = Image.Type.Sliced;
				rootImage.color = color;
			}
			if (button != null && button.image != null)
			{
				button.image.sprite = roundedSprite;
				button.image.type = Image.Type.Sliced;
				button.image.color = color;
			}
		}

		private static void EnsureRoundedSprite()
		{
			if (roundedSprite != null) return;
			const int size = 64;
			const float radius = 22f;
			Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.filterMode = FilterMode.Bilinear;
			Color[] pixels = new Color[size * size];
			for (int y = 0; y < size; y++)
			{
				for (int x = 0; x < size; x++)
				{
					float px = Mathf.Clamp(x + 0.5f, radius, size - radius);
					float py = Mathf.Clamp(y + 0.5f, radius, size - radius);
					float dx = x + 0.5f - px;
					float dy = y + 0.5f - py;
					float distance = Mathf.Sqrt(dx * dx + dy * dy);
					float alpha = Mathf.Clamp01(radius + 0.5f - distance);
					pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
				}
			}
			texture.SetPixels(pixels);
			texture.Apply(false);
			roundedSprite = Sprite.Create(texture, new Rect(0, 0, size, size),
				new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
				new Vector4(24f, 24f, 24f, 24f));
			roundedSprite.name = "RayRealtyRoundedSprite";
		}

		private static void SetArea(GameObject obj, float xMin, float yMin, float xMax, float yMax)
		{
			RectTransform rect = obj.GetComponent<RectTransform>();
			if (rect == null) return;
			rect.anchorMin = new Vector2(xMin, yMin);
			rect.anchorMax = new Vector2(xMax, yMax);
			rect.pivot = new Vector2(0.5f, 0.5f);
			rect.offsetMin = Vector2.zero;
			rect.offsetMax = Vector2.zero;
		}

		private static void Fill(GameObject obj)
		{
			SetArea(obj, 0f, 0f, 1f, 1f);
		}
		private static void SetupContractorRequest(
	GameObject root,
	Button requestButton,
	Text statusMessage)
		{
			var page = UIFactory.Panel(
				"ContractorRequestPage",
				root.transform,
				Background,
				fullAnchor: true
			);

			MakeBlocking(page);

			var title = UIFactory.Text(
				"RequestTitle",
				"SELECT A PROPERTY",
				page.transform,
				27,
				TextAnchor.MiddleCenter
			);

			title.color = Orange;
			SetArea(title.gameObject, 0.06f, 0.85f, 0.94f, 0.94f);

			// Residential and production properties only.
			// No purchasable businesses.
			var properties = new (string Id, string Name)[]
			{
		("motelroom", "Motel Room"),
		("sweatshop", "Sweatshop"),
		("storageunit", "Storage Unit"),
		("bungalow", "Bungalow"),
		("barn", "Barn"),
		("dockswarehouse", "Docks Warehouse"),
		("manor", "Hyland Manor"),
		("seweroffice", "Sewer Office"),
		("rv", "RV")
			};

			for (int i = 0; i < properties.Length; i++)
			{
				var property = properties[i];

				var (rowGO, rowButton, _) =
					UIFactory.RoundedButtonWithLabel(
						"Property_" + property.Id,
						property.Name,
						page.transform,
						CardColor,
						260, 44, 19,
						Color.white
					);

				float top = 0.835f - i * 0.067f;

				SetArea(
					rowGO,
					0.08f, top - 0.056f,
					0.92f, top
				);

				ApplyRoundedButtonStyle(
					rowGO,
					rowButton,
					CardColor
				);

				ButtonUtils.AddListener(rowButton, () =>
				{
					if (ContractorVisitManager.RequestVisit(property.Id))
					{
						statusMessage.text =
							$"Freddie dispatched to {property.Name}";

						page.SetActive(false);
					}
					else
					{
						
					}

					statusMessage.text =
						$"Contractor requested for {property.Name}";

					page.SetActive(false);
				});
			}

			// Go to property from selected blueprint.
			var (blueprintGO, blueprintButton, _) =
				UIFactory.RoundedButtonWithLabel(
					"UseBlueprintProperty",
					"GO TO SELECTED BLUEPRINT",
					page.transform,
					Orange,
					270, 50, 18,
					Color.black
				);

			SetArea(blueprintGO, 0.07f, 0.105f, 0.93f, 0.175f);
			ApplyRoundedButtonStyle(
				blueprintGO, blueprintButton, Orange
			);

			var feedback = UIFactory.Text(
				"SelectionFeedback",
				"",
				page.transform,
				16,
				TextAnchor.MiddleCenter
			);

			SetArea(feedback.gameObject, 0.08f, 0.18f, 0.92f, 0.22f);

			ButtonUtils.AddListener(blueprintButton, () =>
			{
				var blueprint = ContractorManager.SelectedBlueprint;

				if (blueprint == null)
				{
					feedback.text = "Select a blueprint first.";
					return;
				}

				bool supported = false;

				foreach (var property in properties)
				{
					if (property.Id == blueprint.PropertyId)
					{
						supported = true;
						break;
					}
				}

				if (!supported)
				{
					feedback.text = "Unsupported property.";
					return;
				}

				ContractorVisitManager.RequestVisit(
					blueprint.PropertyId
				);

				statusMessage.text =
					$"Contractor requested for {blueprint.PropertyId}";

				page.SetActive(false);
			});

			// Cancel and return home.
			var (cancelGO, cancelButton, _) =
				UIFactory.RoundedButtonWithLabel(
					"CancelContractorRequest",
					"CANCEL",
					page.transform,
					ButtonColor,
					240, 45, 18,
					Color.white
				);

			SetArea(cancelGO, 0.12f, 0.025f, 0.88f, 0.09f);
			ApplyRoundedButtonStyle(cancelGO, cancelButton, ButtonColor);

			ButtonUtils.AddListener(cancelButton, () =>
			{
				page.SetActive(false);
			});

			ButtonUtils.AddListener(requestButton, () =>
			{
				feedback.text = "";
				page.SetActive(true);
			});

			page.SetActive(false);
		}
	}
}
