using System.Collections.Generic;
using Godot;
using Remoria.Sim;
using Remoria.Sim.Items;
using Remoria.Sim.Rooms;

namespace Remoria.View.UI;

public partial class WarehousePanel : PanelContainer
{
    [Export] public Texture2D ItemsTexture;

    private World _world;
    private Room _room;
    private int _workers;

    private Label _workerCount;
    private Label _crateStats;
    private GridContainer _items;

    private readonly Dictionary<ItemInfo, HSlider> _sliders = new Dictionary<ItemInfo, HSlider>();
    private readonly Dictionary<ItemInfo, Label> _storedLabels = new Dictionary<ItemInfo, Label>();
    private readonly Dictionary<ItemInfo, Label> _allocatedLabels = new Dictionary<ItemInfo, Label>();

    public override void _Ready()
    {
        _workerCount = GetNode<Label>("VBox/Workers/Count");
        _crateStats = GetNode<Label>("VBox/CrateStats");
        _items = GetNode<GridContainer>("VBox/Items");

        GetNode<Button>("VBox/Header/CloseButton").Pressed += Close;
        GetNode<Button>("VBox/Workers/Minus").Pressed += () => _world.WorkforceService.FireLast(_room);
        GetNode<Button>("VBox/Workers/Plus").Pressed += () => _world.WorkforceService.HireIdle(_room);
    }

    public void Init(World world)
    {
        _world = world;
        // live update while open: items hauled in or taken out
        _world.StorageService.Changed += () =>
        {
            if (Visible)
            {
                Refresh();
            }
        };
        
        _world.WorkforceService.Changed += () =>
        {
            if (Visible)
            {
                Refresh();
            }
        };
        
    }

    public void Open(Room room)
    {
        _room = room;
        Visible = true;
        Build();
    }

    public void Close()
    {
        Visible = false;
        _room = null;
    }



    // --- build the item cards once per open ---

    private void Build()
    {
        foreach (Node child in _items.GetChildren())
        {
            child.QueueFree();
        }
        _sliders.Clear();
        _storedLabels.Clear();
        _allocatedLabels.Clear();

        int crateCount = _world.StorageService.GetCrates(_room).Count;
        foreach (ItemInfo item in ItemInfo.All)
        {
            _items.AddChild(BuildCard(item, crateCount));
        }
        Refresh();
    }

    private Control BuildCard(ItemInfo item, int crateCount)
    {
        VBoxContainer card = new VBoxContainer
        {
            CustomMinimumSize = new Vector2(170, 0),
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
        };

        // top line: icon, name, amount stored here
        HBoxContainer top = new HBoxContainer();
        TextureRect icon = new TextureRect
        {
            Texture = ItemIcon(item),
            CustomMinimumSize = new Vector2(32, 32),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            TextureFilter = TextureFilterEnum.Nearest,
        };
        Label name = new Label
        {
            Text = item.Id,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center,
        };
        Label stored = new Label { VerticalAlignment = VerticalAlignment.Center };
        top.AddChild(icon);
        top.AddChild(name);
        top.AddChild(stored);

        // slider: crates for this item
        HSlider slider = new HSlider
        {
            MinValue = 0,
            MaxValue = crateCount,
            Step = 1,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
        };
        slider.ValueChanged += value =>
        {
            _world.SetAllocation(_room, item, (int)value);
            Refresh();
        };

        // bottom line: allocated crates and capacity
        Label allocated = new Label
        {
            HorizontalAlignment = HorizontalAlignment.Right,
            Modulate = new Color(1f, 1f, 1f, 0.7f),
        };

        card.AddChild(top);
        card.AddChild(slider);
        card.AddChild(allocated);

        _sliders[item] = slider;
        _storedLabels[item] = stored;
        _allocatedLabels[item] = allocated;
        return card;
    }

    private AtlasTexture ItemIcon(ItemInfo item)
    {
        int size = ViewConstants.TileSize;
        return new AtlasTexture
        {
            Atlas = ItemsTexture,
            Region = new Rect2(item.Sprite * size, new Vector2(size, size)),
        };
    }

    // --- update the numbers ---

    private void Refresh()
    {
        if (_room == null)
        {
            return;
        }

        List<Vector2I> crates = _world.StorageService.GetCrates(_room);
        int capacity = crates.Count > 0 ? _world.StorageService.GetCapacity(crates[0]) : 0;

        int allocated = 0;
        foreach (int count in _room.Storage.Allocation.Values)
        {
            allocated += count;
        }

        _crateStats.Text = $"Crates  {crates.Count} total · {allocated} allocated · {crates.Count - allocated} free";
        
        int workers = _room.Workplace?.Workers.Count ?? 0;
        _workerCount.Text = $"{workers} / {_world.WorkforceService.GetMaxWorkers(_room)}";

        Dictionary<ItemInfo, int> totals = _room.Storage.GetTotals();

        foreach (KeyValuePair<ItemInfo, HSlider> pair in _sliders)
        {
            ItemInfo item = pair.Key;
            int itemCrates = _room.Storage.Get(item);
            totals.TryGetValue(item, out int stored);

            pair.Value.SetValueNoSignal(itemCrates);
            _storedLabels[item].Text = stored.ToString();
            string word = itemCrates == 1 ? "crate" : "crates";
            _allocatedLabels[item].Text = $"{itemCrates} {word} · holds {itemCrates * capacity}";
        }
    }
}