using System.Collections.Generic;
using Godot;
using Remoria.Sim;
using Remoria.Sim.Items;
using Remoria.Sim.Rooms;

namespace Remoria.View.UI;

public partial class WarehousePanel : PanelContainer
{
    
        private World _world;
    private Room _room;
    private int _crateCount;

    private Label _title;
    private VBoxContainer _rows;
    private readonly Dictionary<ItemInfo, HSlider> _sliders = new Dictionary<ItemInfo, HSlider>();
    private readonly Dictionary<ItemInfo, Label> _amounts = new Dictionary<ItemInfo, Label>();

    public override void _Ready()
    {
        _title = GetNode<Label>("VBox/Title");
        _rows = GetNode<VBoxContainer>("VBox/Rows");
        GetNode<Button>("VBox/CloseButton").Pressed += Close;
    }

    public void Init(World world)
    {
        _world = world;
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

    private void Build()
    {
        foreach (Node child in _rows.GetChildren())
        {
            child.QueueFree();
        }
        _sliders.Clear();
        _amounts.Clear();

        _crateCount = _world.StorageService.GetCrates(_room).Count;
        _title.Text = $"{_room.Type.Id} ({_crateCount} crates)";

        foreach (ItemInfo item in ItemInfo.All)
        {
            HBoxContainer row = new HBoxContainer();
            Label name = new Label { Text = item.Id, CustomMinimumSize = new Vector2(60, 0) };
            HSlider slider = new HSlider
            {
                MinValue = 0,
                MaxValue = _crateCount,
                Step = 1,
                CustomMinimumSize = new Vector2(120, 0),
                SizeFlagsVertical = SizeFlags.ShrinkCenter,
            };
            Label amount = new Label();

            slider.ValueChanged += value =>
            {
                _room.Storage.Set(item, (int)value, _crateCount);
                Refresh();
            };

            row.AddChild(name);
            row.AddChild(slider);
            row.AddChild(amount);
            _rows.AddChild(row);

            _sliders[item] = slider;
            _amounts[item] = amount;
        }
        Refresh();
    }

    private void Refresh()
    {
        foreach (KeyValuePair<ItemInfo, HSlider> pair in _sliders)
        {
            int crates = _room.Storage.Get(pair.Key);
            pair.Value.SetValueNoSignal(crates);   // no signal = no loop
            _amounts[pair.Key].Text = $"{crates} ({crates * 50})";
        }
    }
    
}