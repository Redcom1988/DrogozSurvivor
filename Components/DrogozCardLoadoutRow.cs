using DrogozSurvivor.Modules;
using RoR2;
using RoR2.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DrogozSurvivor.Components
{
    public sealed class DrogozCardLoadoutRow : MonoBehaviour
    {
        private LoadoutPanelController panel;
        private Color bodyColor;
        private HGTextMeshProUGUI rowLabel;
        private HGTextMeshProUGUI[] rankLabels;
        private HGButton[] slotButtons;
        private Sprite editIcon;

        public void Build(LoadoutPanelController panel, CharacterBody body, GameObject buttonPrefab)
        {
            this.panel = panel;
            bodyColor = body.bodyColor;

            Transform root = transform;
            PlaceUnderTalent(panel, root);

            Transform labelTransform = root.Find("SlotLabel");
            rowLabel = labelTransform ? labelTransform.GetComponent<HGTextMeshProUGUI>() : null;
            if (rowLabel)
            {
                MakePlainText(rowLabel);
                rowLabel.color = bodyColor;
            }

            AddRim(root);

            Transform checkbox = root.Find("ButtonSelectionHighlight, Checkbox");
            if (checkbox)
                checkbox.gameObject.SetActive(false);

            Transform buttonContainer = root.Find("ButtonContainer");
            if (!buttonContainer)
                return;

            for (int i = buttonContainer.childCount - 1; i >= 0; i--)
                Object.Destroy(buttonContainer.GetChild(i).gameObject);

            HorizontalLayoutGroup layout = buttonContainer.GetComponent<HorizontalLayoutGroup>();
            if (layout)
            {
                layout.spacing = 8f;
                AlignWithVanillaRows(panel, root, layout);
            }

            slotButtons = new HGButton[DrogozCardCatalog.SlotCount];
            rankLabels = new HGTextMeshProUGUI[DrogozCardCatalog.SlotCount];

            for (int i = 0; i < slotButtons.Length; i++)
            {
                int slot = i;
                GameObject buttonObject = Object.Instantiate(buttonPrefab, buttonContainer);
                buttonObject.name = "Card Slot " + (slot + 1);

                HGButton button = buttonObject.GetComponent<HGButton>();
                if (!button)
                    button = buttonObject.AddComponent<HGButton>();

                button.onClick = new Button.ButtonClickedEvent();
                button.onClick.AddListener(() => DrogozCardPicker.Open(panel, this, bodyColor, slot));
                button.updateTextOnHover = true;
                button.hoverLanguageTextMeshController = panel.hoverTextDescription;
                button.requiredTopLayer = panel.requiredUILayerKey;
                button.disableGamepadClick = false;
                button.disablePointerClick = false;
                button.interactable = true;
                LayoutElement slotSize = buttonObject.GetComponent<LayoutElement>();
                if (!slotSize)
                    slotSize = buttonObject.AddComponent<LayoutElement>();
                slotSize.preferredWidth = 104f;
                slotSize.preferredHeight = 104f;

                rankLabels[slot] = CreateRankLabel(buttonObject.transform, slot);
                slotButtons[slot] = button;
            }

            WireSlotNavigation();
            LoadEditIcon();
            Refresh();
        }

        private void AddRim(Transform root)
        {
            Transform highlight = root.Find("ButtonSelectionHighlight, Checkbox/Highlight");
            Image source = highlight ? highlight.GetComponent<Image>() : null;
            if (!source)
                return;

            GameObject rimObject = new GameObject("Rim", typeof(RectTransform));
            rimObject.transform.SetParent(root, false);
            rimObject.transform.SetAsLastSibling();

            RectTransform rect = (RectTransform)rimObject.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(-4f, -4f);
            rect.offsetMax = new Vector2(4f, 4f);

            Image rim = rimObject.AddComponent<Image>();
            rim.sprite = source.sprite;
            rim.type = source.type;
            rim.material = source.material;
            rim.pixelsPerUnitMultiplier = source.pixelsPerUnitMultiplier;
            rim.color = bodyColor;
            rim.raycastTarget = false;
        }

        private static void PlaceUnderTalent(LoadoutPanelController panel, Transform row)
        {
            int talentIndex = -1;
            for (int i = 0; i < panel.transform.childCount; i++)
            {
                Transform label = panel.transform.GetChild(i).Find("SlotLabel");
                LanguageTextMeshController controller = label ?
                    label.GetComponent<LanguageTextMeshController>() : null;
                if (controller && !string.IsNullOrEmpty(controller.token) &&
                    controller.token.Contains("TALENT"))
                {
                    talentIndex = i;
                }
            }

            row.SetSiblingIndex(talentIndex >= 0 ? talentIndex + 1 :
                Mathf.Max(0, panel.transform.childCount - 2));
        }

        private static void AlignWithVanillaRows(LoadoutPanelController panel, Transform row,
            HorizontalLayoutGroup layout)
        {
            for (int i = 0; i < panel.transform.childCount; i++)
            {
                Transform child = panel.transform.GetChild(i);
                if (child == row || child.Find("RowScrollPanel"))
                    continue;

                layout.padding = new RectOffset(136, layout.padding.right,
                    layout.padding.top, layout.padding.bottom);
                return;
            }
        }

        private HGTextMeshProUGUI CreateRankLabel(Transform parent, int slot)
        {
            if (!rowLabel)
                return null;

            GameObject labelObject = Object.Instantiate(rowLabel.gameObject, parent, false);
            labelObject.name = "Rank " + (slot + 1);

            RectTransform rect = (RectTransform)labelObject.transform;
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 2f);
            rect.sizeDelta = new Vector2(-8f, 22f);

            HGTextMeshProUGUI label = labelObject.GetComponent<HGTextMeshProUGUI>();
            label.fontSize = 20f;
            label.alignment = TextAlignmentOptions.Bottom;
            label.color = bodyColor;
            label.margin = Vector4.zero;
            label.raycastTarget = false;
            labelObject.SetActive(false);
            return label;
        }

        private void WireSlotNavigation()
        {
            for (int i = 0; i < slotButtons.Length; i++)
            {
                Navigation navigation = slotButtons[i].navigation;
                navigation.mode = Navigation.Mode.Automatic;
                navigation.selectOnLeft = slotButtons[(i + slotButtons.Length - 1) % slotButtons.Length];
                navigation.selectOnRight = slotButtons[(i + 1) % slotButtons.Length];
                slotButtons[i].navigation = navigation;
            }
        }

        private void LoadEditIcon()
        {
            if (!editIcon)
                editIcon = LegacyResourcesAPI.Load<Sprite>("Textures/MiscIcons/texEditIcon");
        }

        private void OnEnable()
        {
            DrogozCardLoadoutStorage.Changed += OnStorageChanged;
            Refresh();
        }

        private void OnDisable()
        {
            DrogozCardLoadoutStorage.Changed -= OnStorageChanged;
        }

        private void OnStorageChanged()
        {
            Refresh();
        }

        public void Refresh()
        {
            Refresh(DrogozCardLoadoutStorage.Current);
        }

        internal void Refresh(CardLoadout loadout)
        {
            if (slotButtons == null || rankLabels == null)
                return;

            if (rowLabel)
                rowLabel.text = "Loadout Cards";

            for (int i = 0; i < slotButtons.Length; i++)
            {
                string cardId = string.Empty;
                int rank = 0;
                if (loadout != null && loadout.Slots != null && i < loadout.Slots.Length)
                {
                    CardSlot slot = loadout.Slots[i];
                    cardId = slot.CardId;
                    rank = slot.Rank;
                }
                bool selected = !string.IsNullOrEmpty(cardId) && rank > 0;
                CardDefinition card = selected ? FindCard(cardId) : null;

                HGButton button = slotButtons[i];
                if (!button)
                    continue;

                string title;
                string description;
                if (selected)
                {
                    title = card != null ? card.Name : cardId;
                    description = card != null ? card.Description : string.Empty;
                    description += "\nRank " + Mathf.Clamp(rank, 1, DrogozCardCatalog.MaxRank)
                        + " of " + DrogozCardCatalog.MaxRank + ".";
                }
                else
                {
                    title = "Edit Loadout Cards";
                    description = "Choose a card for slot " + (i + 1) + ".";
                }

                SetTooltip(button, selected && card != null && card.Icon != null ? card.Icon : editIcon,
                    title, description, bodyColor);

                Color hoverColor = bodyColor;
                hoverColor.a = 0.2f;
                button.hoverToken = RoR2.Language.GetStringFormatted(
                    "LOGBOOK_HOVER_DESCRIPTION_FORMAT",
                    title,
                    description,
                    ColorUtility.ToHtmlStringRGBA(hoverColor));

                if (rankLabels[i])
                {
                    rankLabels[i].text = "R" + Mathf.Clamp(rank, 1, DrogozCardCatalog.MaxRank);
                    rankLabels[i].gameObject.SetActive(selected);
                }
            }
        }

        private static CardDefinition FindCard(string cardId)
        {
            if (string.IsNullOrEmpty(cardId) || DrogozCardCatalog.Cards == null)
                return null;

            for (int i = 0; i < DrogozCardCatalog.Cards.Length; i++)
            {
                CardDefinition card = DrogozCardCatalog.Cards[i];
                if (card != null && card.Id == cardId)
                    return card;
            }

            return null;
        }

        private static void SetTooltip(HGButton button, Sprite icon, string title,
            string description, Color color)
        {
            TooltipProvider tooltip = button.GetComponent<TooltipProvider>();
            if (!tooltip)
                tooltip = button.gameObject.AddComponent<TooltipProvider>();

            tooltip.titleColor = color;
            tooltip.overrideTitleText = title;
            tooltip.overrideBodyText = description;

            Image image = button.targetGraphic as Image;
            if (image)
            {
                image.sprite = icon;
                image.preserveAspect = true;
            }
        }

        private static void MakePlainText(HGTextMeshProUGUI label)
        {
            LanguageTextMeshController[] controllers = label.GetComponentsInChildren<LanguageTextMeshController>(true);
            for (int i = 0; i < controllers.Length; i++)
            {
                controllers[i].enabled = false;
                Object.Destroy(controllers[i]);
            }
        }
    }
}
