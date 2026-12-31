using System.Collections.Generic;
using Godot;
using Remoria.Sim;
using Remoria.Sim.Items;
using Remoria.Sim.Rooms;

namespace Remoria.View.UI;

public partial class WorkshopPanel : PanelContainer
{
    [Export] public Texture2D ItemsTexture;

    private World _world;
    private Room _room;

    private Label _title;
    private Label _workerCount;
    private HBoxContainer _inputs;
    private HBoxContainer _outputs;
    private Label _time;
    private Label _rate;
    private Label _stock;
    private Label _storage;
    private Label _status;

    public override void _Ready()
    {
        _title = GetNode<Label>("VBox/Header/Title");
        _workerCount = GetNode<Label>("VBox/Workers/Count");
        _inputs = GetNode<HBoxContainer>("VBox/Recipe/Inputs");
        _outputs = GetNode<HBoxContainer>("VBox/Recipe/Outputs");
        _time = GetNode<Label>("VBox/Time/Value");
        _rate = GetNode<Label>("VBox/Rate/Value");
        _stock = GetNode<Label>("VBox/Stock/Value");
        _storage = GetNode<Label>("VBox/Storage/Value");
        _status = GetNode<Label>("VBox/Status/Value");

        GetNode<Button>("VBox/Header/CloseButton").Pressed += Close;
        GetNode<Button>("VBox/Workers/Minus").Pressed += () => _world.WorkforceService.FireLast(_room);
        GetNode<Button>("VBox/Workers/Plus").Pressed += () => _world.WorkforceService.HireIdle(_room);
    }

    public void Init(World world)
    {
        _world = world;
        _world.WorkforceService.Changed += RefreshIfOpen;
        _world.StorageService.Changed += RefreshIfOpen;
        _world.Items.Changed += RefreshIfOpen;
        _world.Structures.Changed += tile => RefreshIfOpen();
    }

    public void Open(Room room)
    {
        _room = room;
        Visible = true;
        BuildRecipe();
        Refresh();
    }

    public void Close()
    {
        Visible = false;
        _room = null;
    }

    private void RefreshIfOpen()
    {
        if (Visible)
        {
            Refresh();
        }
    }

    // --- recipe row: built once per open ---

    private void BuildRecipe()
    {
        CraftInfo craft = _room.Type.Craft;
        _title.Text = Capitalize(_room.Type.Id);
        _time.Text = $"{craft.Time:0.#} s per craft";

        FillItems(_inputs, craft.Inputs);
        FillItems(_outputs, craft.Outputs);
    }

    private void FillItems(HBoxContainer row, Dictionary<ItemInfo, int> items)
    {
        foreach (Node child in row.GetChildren())
        {
            child.QueueFree();
        }
        foreach (KeyValuePair<ItemInfo, int> pair in items)
        {
            row.AddChild(Icon(pair.Key));
            row.AddChild(new Label { Text = $"{pair.Value} {pair.Key.Id}" });
        }
    }

    private TextureRect Icon(ItemInfo item)
    {
        int size = ViewConstants.TileSize;
        return new TextureRect
        {
            Texture = new AtlasTexture
            {
                Atlas = ItemsTexture,
                Region = new Rect2(item.Sprite * size, new Vector2(size, size)),
            },
            CustomMinimumSize = new Vector2(32, 32),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            TextureFilter = TextureFilterEnum.Nearest,
        };
    }

    // --- numbers: every time something changes ---

    private void Refresh()
    {
        if (_room == null)
        {
            return;
        }

        CraftInfo craft = _room.Type.Craft;
        int workers = _room.Workplace?.Workers.Count ?? 0;
        int stations = _world.GetStations(_room).Count;

        _workerCount.Text = $"{workers} / {_world.WorkforceService.GetMaxWorkers(_room)}";

        // output per minute: staffed stations x crafts per minute x amount
        int working = Mathf.Min(workers, stations);
        List<string> rates = new List<string>();
        foreach (KeyValuePair<ItemInfo, int> output in craft.Outputs)
        {
            float perMinute = working * 60f / craft.Time * output.Value;
            rates.Add($"~{perMinute:0.#} {output.Key.Id} / min");
        }
        _rate.Text = string.Join(", ", rates);

        // inputs available anywhere: in crates + on the ground
        Dictionary<ItemInfo, int> stored = _world.StorageService.GetTotals();
        Dictionary<ItemInfo, int> loose = _world.Items.GetTotals();
        List<string> stock = new List<string>();
        string missingInput = null;
        foreach (ItemInfo input in craft.Inputs.Keys)
        {
            stored.TryGetValue(input, out int inCrates);
            loose.TryGetValue(input, out int onGround);
            int total = inCrates + onGround;
            stock.Add($"{input.Id}: {total} available");
            if (total < craft.Inputs[input])
            {
                missingInput = input.Id;
            }
        }
        _stock.Text = string.Join(", ", stock);

        // output crates of this workshop
        List<Vector2I> crates = _world.StorageService.GetCrates(_room);
        int capacity = 0;
        foreach (Vector2I crate in crates)
        {
            capacity += _world.StorageService.GetCapacity(crate);
        }
        Dictionary<ItemInfo, int> held = _room.Storage?.GetTotals() ?? new Dictionary<ItemInfo, int>();
        int heldCount = 0;
        foreach (int count in held.Values)
        {
            heldCount += count;
        }
        _storage.Text = crates.Count == 0 ? "no crates" : $"{heldCount} / {capacity} in {crates.Count} crates";

        // status: the first reason it isn't producing
        bool full = true;
        foreach (ItemInfo output in craft.Outputs.Keys)
        {
            if (_world.StorageService.FindOutputCrate(_room, output) != null)
            {
                full = false;
            }
        }

        if (stations == 0)
        {
            _status.Text = $"No {craft.Station.Id}";
        }
        else if (workers == 0)
        {
            _status.Text = "No workers";
        }
        else if (missingInput != null)
        {
            _status.Text = $"No {missingInput}";
        }
        else if (full)
        {
            _status.Text = "Crates full";
        }
        else
        {
            _status.Text = "Working";
        }
    }

    private static string Capitalize(string text)
    {
        return text.Length == 0 ? text : char.ToUpper(text[0]) + text.Substring(1);
    }
}