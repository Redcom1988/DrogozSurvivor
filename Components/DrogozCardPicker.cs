using DrogozSurvivor.Modules;
using RoR2;
using RoR2.UI;
using RoR2BepInExPack.GameAssetPathsBetter;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DrogozSurvivor.Components
{
    public sealed class DrogozCardPicker : MonoBehaviour
    {
        private class Entry
        {
            public CardDefinition Card;
            public HGButton Button;
        }

        private const int CatalogColumns = 8;
        private const float CatalogHeight = 264f;

        private static UILayer layer;
        private static GameObject rowPrefab;
        private static GameObject loadoutButtonPrefab;
        private static GameObject menuButtonPrefab;
        private static Sprite editIcon;
        private static Sprite plateSprite;
        private static DrogozCardPicker open;

        private LoadoutPanelController panel;
        private DrogozCardLoadoutRow row;
        private CardLoadout loadout;
        private Color bodyColor;
        private UILayerKey key;
        private MPEventSystemLocator locator;
        private int active;
        private bool closing;

        private HGButton[] slotButtons;
        private HGTextMeshProUGUI[] slotRankLabels;
        private HGTextMeshProUGUI pointsLabel;
        private HGTextMeshProUGUI validationLabel;
        private HGTextMeshProUGUI activeLabel;
        private HGTextMeshProUGUI rankLabel;
        private MPButton minusButton;
        private MPButton plusButton;
        private MPButton clearButton;
        private MPButton closeButton;


        private readonly List<Entry> entries = new List<Entry>();
        private readonly List<List<Entry>> catalogRows = new List<List<Entry>>();

        public static bool IsOpen
        {
            get { return open != null; }
        }

        public static void Open(LoadoutPanelController panel, DrogozCardLoadoutRow row,
            Color bodyColor, int slot)
        {
            if (open)
            {
                open.row = row;
                open.Show(slot);
                return;
            }

            if (!DrogozConfig.LoadoutCardsEnabledAtStartup || !panel ||
                DrogozCardLoadoutStorage.Current == null)
                return;

            LoadPrefabs();
            if (!rowPrefab || !loadoutButtonPrefab)
                return;

            CardLoadout workingLoadout = DrogozCardLoadoutStorage.Current.Clone();
            if (workingLoadout == null)
                return;

            Canvas canvas = panel.GetComponentInParent<Canvas>();
            if (!canvas || !canvas.rootCanvas)
                return;

            GameObject pickerObject = NewRect("DrogozCardPicker", canvas.rootCanvas.transform);
            pickerObject.transform.SetAsLastSibling();
            Stretch((RectTransform)pickerObject.transform, Vector2.zero);
            pickerObject.SetActive(false);

            DrogozCardPicker picker = pickerObject.AddComponent<DrogozCardPicker>();
            picker.panel = panel;
            picker.row = row;
            picker.loadout = workingLoadout;
            picker.bodyColor = bodyColor;
            picker.locator = pickerObject.AddComponent<MPEventSystemLocator>();
            picker.key = pickerObject.AddComponent<UILayerKey>();
            picker.key.layer = layer;
            picker.key.onBeginRepresentTopLayer = new UnityEvent();
            picker.key.onEndRepresentTopLayer = new UnityEvent();

            picker.Build();
            open = picker;
            pickerObject.SetActive(true);
            picker.Show(slot);
        }

        private static void LoadPrefabs()
        {
            if (!layer)
            {
                layer = ScriptableObject.CreateInstance<UILayer>();
                layer.priority = 1000;
            }

            if (!rowPrefab)
                rowPrefab = LegacyResourcesAPI.Load<GameObject>("Prefabs/UI/Loadout/Row");

            if (!loadoutButtonPrefab)
                loadoutButtonPrefab = LegacyResourcesAPI.Load<GameObject>("Prefabs/UI/Loadout/LoadoutButton");

            if (!editIcon)
                editIcon = LegacyResourcesAPI.Load<Sprite>("Textures/MiscIcons/texEditIcon");

            if (!menuButtonPrefab)
            {
                menuButtonPrefab = Addressables.LoadAssetAsync<GameObject>(
                    RoR2_Base_UI.NakedButton_prefab).WaitForCompletion();
            }

            if (!plateSprite)
            {
                plateSprite = Addressables.LoadAssetAsync<Sprite>(
                    RoR2_Base_UI.texUIPopupRect_png_texUIPopupRect_).WaitForCompletion();
            }
        }

        private void Build()
        {
            Image dim = gameObject.AddComponent<Image>();
            dim.color = new Color(0f, 0f, 0f, 0.5f);

            Button backgroundButton = gameObject.AddComponent<Button>();
            backgroundButton.targetGraphic = dim;
            backgroundButton.transition = Selectable.Transition.None;
            backgroundButton.onClick = new Button.ButtonClickedEvent();
            backgroundButton.onClick.AddListener(Close);
            Navigation backgroundNavigation = backgroundButton.navigation;
            backgroundNavigation.mode = Navigation.Mode.None;
            backgroundButton.navigation = backgroundNavigation;

            GameObject columnObject = NewRect("Column", transform);
            RectTransform column = (RectTransform)columnObject.transform;
            column.anchorMin = new Vector2(0.5f, 0.5f);
            column.anchorMax = new Vector2(0.5f, 0.5f);
            column.pivot = new Vector2(0.5f, 0.5f);
            column.sizeDelta = new Vector2(1240f, 0f);
            column.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup columnLayout = columnObject.AddComponent<VerticalLayoutGroup>();
            columnLayout.spacing = 10f;
            columnLayout.childAlignment = TextAnchor.MiddleCenter;
            columnLayout.childControlWidth = true;
            columnLayout.childControlHeight = true;
            columnLayout.childForceExpandWidth = true;
            columnLayout.childForceExpandHeight = false;
            columnLayout.padding = new RectOffset(24, 24, 20, 20);
            ContentSizeFitter panelSize = columnObject.AddComponent<ContentSizeFitter>();
            panelSize.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            panelSize.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            Backing(column);

            pointsLabel = Label(column, CardHeader(), 24f, 44f, bodyColor);
            validationLabel = Label(column, "Fill all 4 slots and use 12 / 12 points.",
                18f, 28f, new Color(1f, 0.65f, 0.25f));
            Label(column, "Equipped slots", 18f, 28f, new Color(0.85f, 0.85f, 0.85f));

            Transform slotRow = IconRow(column, 140f);
            slotButtons = new HGButton[DrogozCardCatalog.SlotCount];
            slotRankLabels = new HGTextMeshProUGUI[DrogozCardCatalog.SlotCount];
            for (int i = 0; i < slotButtons.Length; i++)
            {
                int slot = i;
                HGButton button = IconButton(slotRow, editIcon, "Empty slot",
                    "Choose a card for slot " + (slot + 1) + ".", () => Show(slot));
                button.gameObject.name = "Equipped Slot " + (slot + 1);
                button.GetComponent<LayoutElement>().preferredWidth = 104f;
                button.GetComponent<LayoutElement>().preferredHeight = 104f;

                HGTextMeshProUGUI number = OverlayLabel(button.transform, (slot + 1).ToString(),
                    16f, 20f, TextAlignmentOptions.Top, new Color(0.9f, 0.9f, 0.9f), true);
                number.text = (slot + 1).ToString();
                slotRankLabels[slot] = OverlayLabel(button.transform, "R0", 18f, 24f,
                    TextAlignmentOptions.Bottom, bodyColor, false);
                slotButtons[slot] = button;
            }

            Rule(column);
            activeLabel = Label(column, "Slot 1", 20f, 26f, bodyColor);

            Transform controls = IconRow(column, 48f);
            minusButton = TextButton(controls, "Minus", 110f, () => ChangeRank(-1),
                "Decrease rank", "Lower the rank by one. Rank one clears the slot.");
            rankLabel = Label(controls, "R0", 22f, 48f, bodyColor);
            rankLabel.alignment = TextAlignmentOptions.Center;
            rankLabel.GetComponent<LayoutElement>().preferredWidth = 120f;
            plusButton = TextButton(controls, "Plus", 100f, () => ChangeRank(1),
                "Increase rank", "Raise the rank by one, up to rank " + DrogozCardCatalog.MaxRank + ".");
            clearButton = TextButton(controls, "Clear", 150f, ClearActiveSlot,
                "Clear slot", "Remove the card from this slot.");

            BuildCatalog(column);

            Transform closeRow = IconRow(column, 48f);
            closeButton = TextButton(closeRow, "Close", 200f, CloseOrSave,
                "Close", "Close without saving or save a valid loadout.");

            WireNavigation();
        }

        private void BuildCatalog(Transform column)
        {
            Label(column, "Available cards", 18f, 30f, new Color(0.85f, 0.85f, 0.85f));

            GameObject catalogObject = NewRect("Cards", column);
            LayoutElement catalogSize = catalogObject.AddComponent<LayoutElement>();
            catalogSize.minHeight = CatalogHeight;
            catalogSize.preferredHeight = CatalogHeight;
            catalogSize.flexibleHeight = 0f;

            GridLayoutGroup grid = catalogObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(128f, 128f);
            grid.spacing = new Vector2(8f, 8f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = CatalogColumns;
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.UpperCenter;

            CardDefinition[] cards = DrogozCardCatalog.Cards;
            if (cards != null)
            {
                for (int i = 0; i < cards.Length; i++)
                {
                    CardDefinition card = cards[i];
                    if (card == null || string.IsNullOrEmpty(card.Id))
                        continue;

                    int rowIndex = entries.Count / CatalogColumns;
                    while (catalogRows.Count <= rowIndex)
                        catalogRows.Add(new List<Entry>());

                    HGButton button = IconButton(catalogObject.transform, card.Icon ? card.Icon : editIcon,
                        card.Name, card.Description, () => Pick(card.Id));
                    button.gameObject.name = "Card: " + card.Name;
                    LayoutElement cardSize = button.GetComponent<LayoutElement>();
                    if (!cardSize)
                        cardSize = button.gameObject.AddComponent<LayoutElement>();
                    cardSize.minWidth = 0f;
                    cardSize.minHeight = 0f;
                    cardSize.preferredWidth = 128f;
                    cardSize.preferredHeight = 128f;
                    OverlayLabel(button.transform, card.Name, 14f, 30f,
                        TextAlignmentOptions.Bottom, Color.white, false);

                    Entry entry = new Entry { Card = card, Button = button };
                    entries.Add(entry);
                    catalogRows[rowIndex].Add(entry);
                }
            }

            if (entries.Count == 0)
                Label(catalogObject.transform, "No loadout cards are available.", 18f, 40f, Color.white);
        }

        private HGButton IconButton(Transform parent, Sprite icon, string title,
            string description, UnityAction onClick)
        {
            HGButton button = Object.Instantiate(loadoutButtonPrefab, parent).GetComponent<HGButton>();
            if (!button)
                button = button.gameObject.AddComponent<HGButton>();

            if (!button.GetComponent<LayoutElement>())
                button.gameObject.AddComponent<LayoutElement>();

            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.AddListener(onClick);
            button.updateTextOnHover = false;
            button.requiredTopLayer = key;
            button.disableGamepadClick = false;
            button.disablePointerClick = false;
            button.interactable = true;
            SetIcon(button, icon);
            SetTooltip(button, title, description, bodyColor);
            return button;
        }

        private MPButton TextButton(Transform parent, string text, float width,
            UnityAction onClick, string tooltipTitle, string tooltipBody)
        {
            GameObject prefab = menuButtonPrefab ? menuButtonPrefab : loadoutButtonPrefab;
            GameObject buttonObject = Object.Instantiate(prefab, parent);
            buttonObject.name = text;

            MPButton button = buttonObject.GetComponent<MPButton>();
            if (!button)
                button = buttonObject.AddComponent<MPButton>();

            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.AddListener(onClick);
            button.requiredTopLayer = key;
            button.disableGamepadClick = false;
            button.disablePointerClick = false;
            button.interactable = true;

            LayoutElement size = buttonObject.GetComponent<LayoutElement>();
            if (!size)
                size = buttonObject.AddComponent<LayoutElement>();
            size.preferredWidth = width;
            size.preferredHeight = 48f;

            SetButtonText(buttonObject, text);
            SetTooltip(button, tooltipTitle, tooltipBody, bodyColor);
            return button;
        }

        private static void SetButtonText(GameObject buttonObject, string text)
        {
            LanguageTextMeshController[] controllers =
                buttonObject.GetComponentsInChildren<LanguageTextMeshController>(true);
            for (int i = 0; i < controllers.Length; i++)
            {
                controllers[i].enabled = false;
                Object.Destroy(controllers[i]);
            }

            HGTextMeshProUGUI[] labels =
                buttonObject.GetComponentsInChildren<HGTextMeshProUGUI>(true);
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i].text = text;
                labels[i].raycastTarget = false;
            }
            if (labels.Length > 0)
                return;

            HGTextMeshProUGUI label = new GameObject("Text", typeof(RectTransform))
                .AddComponent<HGTextMeshProUGUI>();
            label.transform.SetParent(buttonObject.transform, false);
            Stretch(label.rectTransform, Vector2.zero);
            label.text = text;
            label.fontSize = 20f;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.white;
            label.raycastTarget = false;
        }

        private HGTextMeshProUGUI Label(Transform parent, string text, float size,
            float height, Color color)
        {
            Transform source = rowPrefab.transform.Find("SlotLabel");
            GameObject labelObject;
            if (source)
            {
                labelObject = Object.Instantiate(source.gameObject, parent, false);
            }
            else
            {
                labelObject = new GameObject("Label", typeof(RectTransform));
                labelObject.transform.SetParent(parent, false);
                labelObject.AddComponent<HGTextMeshProUGUI>();
            }

            labelObject.name = "Label";
            Stretch((RectTransform)labelObject.transform, Vector2.zero);

            HGTextMeshProUGUI label = labelObject.GetComponent<HGTextMeshProUGUI>();
            MakePlainText(label);
            label.text = text;
            label.fontSize = size;
            label.alignment = TextAlignmentOptions.Center;
            label.color = color;
            label.margin = Vector4.zero;
            label.raycastTarget = false;

            ContentSizeFitter oldFitter = labelObject.GetComponent<ContentSizeFitter>();
            if (oldFitter)
                Object.Destroy(oldFitter);

            LayoutElement layout = labelObject.GetComponent<LayoutElement>();
            if (!layout)
                layout = labelObject.AddComponent<LayoutElement>();
            layout.minHeight = height;
            layout.preferredHeight = height;
            layout.flexibleHeight = 0f;
            return label;
        }

        private HGTextMeshProUGUI OverlayLabel(Transform parent, string text, float size,
            float height, TextAlignmentOptions alignment, Color color, bool top)
        {
            HGTextMeshProUGUI label = Label(parent, text, size, height, color);
            RectTransform rect = label.rectTransform;
            rect.anchorMin = top ? new Vector2(0f, 1f) : new Vector2(0f, 0f);
            rect.anchorMax = top ? new Vector2(1f, 1f) : new Vector2(1f, 0f);
            rect.pivot = top ? new Vector2(0.5f, 1f) : new Vector2(0.5f, 0f);
            rect.anchoredPosition = top ? new Vector2(0f, -2f) : new Vector2(0f, 2f);
            rect.sizeDelta = new Vector2(-8f, height);
            label.alignment = alignment;
            return label;
        }

        private static Transform IconRow(Transform parent, float height)
        {
            GameObject rowObject = NewRect("Row", parent);
            HorizontalLayoutGroup layout = rowObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            rowObject.AddComponent<LayoutElement>().preferredHeight = height;
            return rowObject.transform;
        }

        private void Backing(Transform column)
        {
            GameObject backingObject = NewRect("Backing", column);
            backingObject.transform.SetAsFirstSibling();
            Stretch((RectTransform)backingObject.transform, Vector2.zero);

            Image backing = backingObject.AddComponent<Image>();
            backing.color = new Color(0.16f, 0.17f, 0.19f, 1f);
            backing.raycastTarget = false;
            backingObject.AddComponent<LayoutElement>().ignoreLayout = true;

            if (!plateSprite)
                return;

            GameObject edgeObject = NewRect("Edge", backingObject.transform);
            Stretch((RectTransform)edgeObject.transform, Vector2.zero);
            Image edge = edgeObject.AddComponent<Image>();
            edge.sprite = plateSprite;
            edge.type = Image.Type.Sliced;
            edge.color = new Color(0.6f, 0.6f, 0.65f, 1f);
            edge.raycastTarget = false;
        }

        private static void Rule(Transform parent)
        {
            GameObject ruleObject = NewRect("Rule", parent);
            Image rule = ruleObject.AddComponent<Image>();
            rule.color = new Color(0.6f, 0.6f, 0.65f, 0.5f);
            rule.raycastTarget = false;
            ruleObject.AddComponent<LayoutElement>().preferredHeight = 2f;
        }

        private RectTransform TakeFrame()
        {
            Transform source = rowPrefab.transform.Find("ButtonSelectionHighlight, Checkbox");
            if (!source)
                return null;

            GameObject frameObject = Object.Instantiate(source.gameObject);
            frameObject.name = "Selection Frame";
            frameObject.SetActive(false);
            return (RectTransform)frameObject.transform;
        }

        private void WireNavigation()
        {
            for (int i = 0; i < slotButtons.Length; i++)
            {
                SetNavigation(slotButtons[i],
                    slotButtons[(i + slotButtons.Length - 1) % slotButtons.Length],
                    slotButtons[(i + 1) % slotButtons.Length],
                    null,
                    minusButton);
            }

            MPButton[] controls = { minusButton, plusButton, clearButton };
            for (int i = 0; i < controls.Length; i++)
            {
                Selectable down = entries.Count > 0
                    ? entries[Mathf.Min(i, entries.Count - 1)].Button
                    : closeButton;
                SetNavigation(controls[i], controls[(i + controls.Length - 1) % controls.Length],
                    controls[(i + 1) % controls.Length], slotButtons[Mathf.Min(i, slotButtons.Length - 1)], down);
            }

            for (int rowIndex = 0; rowIndex < catalogRows.Count; rowIndex++)
            {
                List<Entry> rowEntries = catalogRows[rowIndex];
                for (int column = 0; column < rowEntries.Count; column++)
                {
                    Selectable up = rowIndex > 0
                        ? catalogRows[rowIndex - 1][Mathf.Min(column, catalogRows[rowIndex - 1].Count - 1)].Button
                        : controls[Mathf.Min(column, controls.Length - 1)];
                    Selectable down = rowIndex + 1 < catalogRows.Count
                        ? catalogRows[rowIndex + 1][Mathf.Min(column, catalogRows[rowIndex + 1].Count - 1)].Button
                        : closeButton;

                    SetNavigation(rowEntries[column].Button,
                        rowEntries[(column + rowEntries.Count - 1) % rowEntries.Count].Button,
                        rowEntries[(column + 1) % rowEntries.Count].Button,
                        up,
                        down);
                }
            }

            Selectable closeUp = entries.Count > 0
                ? entries[entries.Count - 1].Button
                : minusButton;
            SetNavigation(closeButton, clearButton, clearButton, closeUp, null);
        }

        private static void SetNavigation(Selectable selectable, Selectable left, Selectable right,
            Selectable up, Selectable down)
        {
            Navigation navigation = new Navigation();
            navigation.mode = Navigation.Mode.Explicit;
            navigation.selectOnLeft = left;
            navigation.selectOnRight = right;
            navigation.selectOnUp = up;
            navigation.selectOnDown = down;
            selectable.navigation = navigation;
        }

        public void Show(int slot)
        {
            active = Mathf.Clamp(slot, 0, DrogozCardCatalog.SlotCount - 1);
            Refresh();

            MPEventSystem eventSystem = locator ? locator.eventSystem : null;
            if (eventSystem == null || (int)eventSystem.currentInputSource != 1)
                return;

            Entry current = FindEntry(ActiveCardId());
            GameObject selected = current != null
                ? current.Button.gameObject
                : slotButtons[active].gameObject;
            eventSystem.SetSelectedObject(selected);
        }

        private void Pick(string cardId)
        {
            if (string.IsNullOrEmpty(cardId))
                return;

            for (int i = 0; i < DrogozCardCatalog.SlotCount; i++)
            {
                CardSlot slot = loadout.Slots[i];
                if (slot.CardId == cardId && i != active)
                {
                    Show(i);
                    return;
                }
            }

            if (loadout.GetRank(cardId) > 0)
            {
                Refresh();
                return;
            }

            if (CanReplaceWith(cardId, 1))
            {
                loadout.SetSlot(active, cardId, 1);
                Changed();
            }
        }

        private void ChangeRank(int delta)
        {
            int nextRank = Mathf.Clamp(ActiveRank() + delta, 0, DrogozCardCatalog.MaxRank);
            if (nextRank == ActiveRank())
                return;

            if (nextRank == 0)
            {
                ClearActiveSlot();
                return;
            }

            string cardId = ActiveCardId();
            if (string.IsNullOrEmpty(cardId) || !CanReplaceWith(cardId, nextRank))
                return;

            loadout.SetSlot(active, cardId, nextRank);
            Changed();
        }

        private void ClearActiveSlot()
        {
            CardSlot slot = loadout.Slots[active];
            if (string.IsNullOrEmpty(slot.CardId) && slot.Rank == 0)
                return;

            loadout.ClearSlot(active);
            Changed();
        }

        private bool CanReplaceWith(string cardId, int rank)
        {
            if (rank < 1 || rank > DrogozCardCatalog.MaxRank || string.IsNullOrEmpty(cardId))
                return false;

            CardSlot activeSlot = loadout.Slots[active];
            for (int i = 0; i < loadout.Slots.Length; i++)
            {
                if (i != active && loadout.Slots[i].CardId == cardId)
                    return false;
            }

            int points = loadout.TotalPoints() - Mathf.Max(0, activeSlot.Rank) + rank;
            return points <= DrogozCardCatalog.PointLimit;
        }

        private string ActiveCardId()
        {
            return loadout.Slots[active].CardId;
        }

        private int ActiveRank()
        {
            CardSlot slot = loadout.Slots[active];
            return string.IsNullOrEmpty(slot.CardId)
                ? 0
                : Mathf.Clamp(slot.Rank, 0, DrogozCardCatalog.MaxRank);
        }

        private void Changed()
        {
            Refresh();
            if (row)
                row.Refresh(loadout);
        }

        private void Refresh()
        {
            if (slotButtons == null)
                return;

            string cardId = ActiveCardId();
            int rank = ActiveRank();
            CardDefinition activeCard = FindCard(cardId);

            pointsLabel.text = CardHeader(loadout.TotalPoints());
            activeLabel.text = "Slot " + (active + 1) + " - " + (activeCard != null ? activeCard.Name : "Empty");
            rankLabel.text = "R" + rank;

            for (int i = 0; i < slotButtons.Length; i++)
            {
                CardSlot slot = loadout.Slots[i];
                string slotId = slot.CardId;
                int slotRank = string.IsNullOrEmpty(slotId)
                    ? 0
                    : Mathf.Clamp(slot.Rank, 1, DrogozCardCatalog.MaxRank);
                CardDefinition card = FindCard(slotId);
                bool selected = i == active;

                SetIcon(slotButtons[i], card != null && card.Icon != null ? card.Icon : editIcon);
                SetTooltip(slotButtons[i], card != null ? card.Name : "Empty slot",
                    card != null
                        ? card.Description + "\nRank " + slotRank + " of " + DrogozCardCatalog.MaxRank + "."
                        : "Choose a card for slot " + (i + 1) + ".",
                    bodyColor);

                slotRankLabels[i].text = slotRank > 0 ? "R" + slotRank : "+";
                LayoutElement size = slotButtons[i].GetComponent<LayoutElement>();
                size.preferredWidth = 112f;
                size.preferredHeight = 112f;
                Dim(slotButtons[i], selected ? 1f : 0.65f);
            }

            Entry currentEntry = FindEntry(cardId);
            for (int i = 0; i < entries.Count; i++)
            {
                bool current = entries[i].Card.Id == cardId;
                Dim(entries[i].Button, current ? 1f : 0.55f);
            }

            minusButton.interactable = rank > 0;
            plusButton.interactable = rank > 0 && rank < DrogozCardCatalog.MaxRank
                && CanReplaceWith(cardId, rank + 1);
            clearButton.interactable = rank > 0 || !string.IsNullOrEmpty(cardId);
            closeButton.interactable = true;
            SetButtonText(closeButton.gameObject, loadout.IsComplete() ? "Save" : "Close");
            SetTooltip(closeButton, loadout.IsComplete() ? "Save" : "Close", loadout.IsComplete()
                ? "Save this complete loadout and close the picker."
                : "Close without saving. Fill all four slots and use exactly 12 points to save.", bodyColor);
            int filledSlots = 0;
            for (int i = 0; i < loadout.Slots.Length; i++)
            {
                if (!string.IsNullOrEmpty(loadout.Slots[i].CardId) && loadout.Slots[i].Rank > 0)
                    filledSlots++;
            }
            int missingSlots = Mathf.Max(0, DrogozCardCatalog.SlotCount - filledSlots);
            int missingPoints = Mathf.Max(0, DrogozCardCatalog.PointLimit - loadout.TotalPoints());
            validationLabel.text = loadout.IsComplete()
                ? "Loadout valid. Press Save."
                : "Needs " + missingSlots + " card(s) and " + missingPoints + " point(s).";
            SetTooltip(plusButton, "Increase rank", plusButton.interactable
                ? "Raise the rank by one."
                : "The rank or point limit has been reached.", bodyColor);
        }

        private static string CardHeader(int points = 0)
        {
            return "Loadout Cards    " + points + " / " + DrogozCardCatalog.PointLimit + " points";
        }

        private Entry FindEntry(string cardId)
        {
            if (string.IsNullOrEmpty(cardId))
                return null;

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Card.Id == cardId)
                    return entries[i];
            }

            return null;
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

        private static void Dim(Selectable button, float multiplier)
        {
            ColorBlock colors = button.colors;
            colors.colorMultiplier = multiplier;
            button.colors = colors;
        }

        private void Park(RectTransform frame, HGButton button)
        {
            if (!frame)
                return;

            if (!button)
            {
                frame.gameObject.SetActive(false);
                return;
            }

            frame.SetParent(button.transform, false);
            frame.SetAsFirstSibling();
            frame.anchorMin = Vector2.zero;
            frame.anchorMax = Vector2.one;
            frame.offsetMin = new Vector2(4f, 4f);
            frame.offsetMax = new Vector2(-4f, -4f);

            Graphic[] graphics = frame.GetComponentsInChildren<Graphic>(true);
            for (int i = 0; i < graphics.Length; i++)
            {
                graphics[i].raycastTarget = false;
                graphics[i].color = bodyColor;
            }

            frame.gameObject.SetActive(true);
        }

        private static void SetIcon(Selectable button, Sprite icon)
        {
            Image image = button.targetGraphic as Image;
            if (!image)
                return;

            image.sprite = icon;
            image.preserveAspect = true;
        }

        private static void SetTooltip(Selectable button, string title, string description, Color color)
        {
            TooltipProvider tooltip = button.GetComponent<TooltipProvider>();
            if (!tooltip)
                tooltip = button.gameObject.AddComponent<TooltipProvider>();

            tooltip.titleColor = color;
            tooltip.overrideTitleText = title;
            tooltip.overrideBodyText = description;
        }

        private static GameObject NewRect(string name, Transform parent)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform));
            gameObject.transform.SetParent(parent, false);
            return gameObject;
        }

        private static void Stretch(RectTransform rect, Vector2 offsets)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = offsets;
            rect.offsetMax = offsets;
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

        private void Update()
        {
            MPEventSystem eventSystem = locator ? locator.eventSystem : null;
            if (eventSystem != null && eventSystem.player != null && key && key.representsTopLayer
                && eventSystem.player.GetButtonDown("UICancel"))
            {
                Close();
            }
        }

        private void CloseOrSave()
        {
            if (loadout != null && loadout.IsComplete())
                SaveAndClose();
            else
                Close();
        }

        public void Close()
        {
            if (closing)
                return;
            closing = true;
            if (row)
                row.Refresh(DrogozCardLoadoutStorage.Current);

            if (open == this)
                open = null;
            Object.Destroy(gameObject);
        }

        private void SaveAndClose()
        {
            if (closing || loadout == null || !loadout.IsComplete())
                return;
            closing = true;
            DrogozCardLoadoutStorage.Current = loadout;
            DrogozCardLoadoutStorage.Current.Save();
            if (row)
                row.Refresh(DrogozCardLoadoutStorage.Current);

            if (open == this)
                open = null;
            Object.Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (open == this)
                open = null;
        }
    }
}
