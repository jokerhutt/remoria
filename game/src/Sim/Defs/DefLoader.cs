using System;
using System.Collections.Generic;
using System.Text.Json;
using Godot;
using Remoria.Sim.Floors;
using Remoria.Sim.Items;
using Remoria.Sim.Rooms;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Defs;

public class DefLoader
{

    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
    };

    public static void LoadAll()
    {
        List<string> errors = new List<string>();

        LoadItems(errors);
        LoadFloors(errors);
        LoadStructures(errors);
        LoadRooms(errors);

        if (errors.Count > 0)
        {
            string message = "Data errors:\n" + string.Join("\n", errors);
            GD.PushError(message);
            throw new InvalidOperationException(message);
        }
    }

    private static void LoadItems(List<string> errors)
    {
        string text = FileAccess.GetFileAsString("res://data/items.json");
        Dictionary<string, ItemJson> raw = JsonSerializer.Deserialize <Dictionary<string, ItemJson>>(text, Options);

        foreach (KeyValuePair<string, ItemJson> entry in raw)
        {
            string id = entry.Key;
            ItemJson json = entry.Value;
           
            if (json.StackSize <= 0)
            {
                errors.Add($"{id}: StackSize must be > 0");
                continue;
            }

            if (json.Sprite == null || json.Sprite.Length != 2)
            {
                errors.Add($"{id}: sprite must be [column, row]");
                continue;
            }
            
            Vector2I sprite = new Vector2I(json.Sprite[0], json.Sprite[1]);
            ItemInfo.Register(new ItemInfo(id, json.StackSize, sprite));
            
        }
        
    }
    
    private static void LoadFloors(List<string> errors)
    {
        string text = FileAccess.GetFileAsString("res://data/floors.json");
        Dictionary<string, FloorJson> raw = JsonSerializer.Deserialize<Dictionary<string, FloorJson>>(text, Options);

        foreach (KeyValuePair<string, FloorJson> entry in raw)
        {
            string id = entry.Key;
            FloorJson json = entry.Value;

            if (json.Sprite == null || json.Sprite.Length != 2)
            {
                errors.Add($"{id}: sprite must be [column, row]");
                continue;
            }

            if (json.MoveCost <= 0)
            {
                errors.Add($"{id}: moveCost must be > 0");
                continue;
            }

            Dictionary<ItemInfo, int> cost = new Dictionary<ItemInfo, int>();
            if (json.Cost != null)
            {
                foreach (KeyValuePair<string, int> pair in json.Cost)
                {
                    if (!ItemInfo.TryGet(pair.Key, out ItemInfo item))
                    {
                        errors.Add($"{id}: cost item \"{pair.Key}\" is not an item");
                        continue;
                    }
                    cost[item] = pair.Value;
                }
            }

            if (cost.Count > 0 && json.BuildTime <= 0)
            {
                errors.Add($"{id}: has a cost but buildTime must be > 0");
                continue;
            }

            Vector2I sprite = new Vector2I(json.Sprite[0], json.Sprite[1]);
            FloorInfo.Register(new FloorInfo(id, sprite, json.MoveCost, cost, json.BuildTime));
        }
    }

    private static void LoadStructures(List<string> errors)
    {

        string text = FileAccess.GetFileAsString("res://data/structures.json");
        Dictionary<string, StructureJson> raw =
            JsonSerializer.Deserialize<Dictionary<string, StructureJson>>(text, Options);

        foreach (KeyValuePair<string, StructureJson> entry in raw)
        {
            string id = entry.Key;
            StructureJson json = entry.Value;

            if (!Enum.TryParse(json.Kind, out StructureKind kind))
            {
                errors.Add($"{id}: unknown kind \"{json.Kind}\"");
                continue;
            }

            if (json.Size == null || json.Size.Length != 2)
            {
                errors.Add($"{id}: size must be [width, height]");
                continue;
            }

            if (json.MaxHp <= 0)
            {
                errors.Add($"{id}: maxHp must be > 0");
                continue;
            }

            if (json.Sprite == null || json.Sprite.Length != 2)
            {
                errors.Add($"{id}: sprite must be [column, row]");
                continue;
            }
            
            

            Vector2I size = new Vector2I(json.Size[0], json.Size[1]);
            Vector2I sprite = new Vector2I(json.Sprite[0], json.Sprite[1]);
            
            List<StructurePart> parts = new List<StructurePart>();
            if (json.Parts == null)
            {
                parts.Add(new StructurePart(Vector2I.Zero, PartRole.Body, sprite));   // single tile
            }
            else
            {
                bool partsOk = true;
                foreach (PartJson part in json.Parts)
                {
                    if (part.At == null || part.At.Length != 2 || part.Sprite == null || part.Sprite.Length != 2
                        || !Enum.TryParse(part.Role, true, out PartRole role))
                    {
                        errors.Add($"{id}: each part needs at [x, y], a role and sprite [column, row]");
                        partsOk = false;
                        break;
                    }
                    Vector2I at = new Vector2I(part.At[0], part.At[1]);
                    if (at.X < 0 || at.Y < 0 || at.X >= size.X || at.Y >= size.Y)
                    {
                        errors.Add($"{id}: part at {at} is outside its size {size}");
                        partsOk = false;
                        break;
                    }
                    parts.Add(new StructurePart(at, role, new Vector2I(part.Sprite[0], part.Sprite[1])));
                }
                if (!partsOk)
                {
                    continue;
                }
            }
            
            HarvestInfo harvest = null;
            if (json.Harvest != null)
            {
                if (!ItemInfo.TryGet(json.Harvest.Yield, out ItemInfo yield))
                {
                    errors.Add($"{id}: harvest yield \"{json.Harvest.Yield}\" is not an item");
                    continue;
                }
                harvest = new HarvestInfo(json.Harvest.Time, yield, json.Harvest.Amount);
            }

            Dictionary<ItemInfo, int> cost = new Dictionary<ItemInfo, int>();
            if (json.Cost != null)
            {
                foreach (KeyValuePair<string, int> pair in json.Cost)
                {
                    if (!ItemInfo.TryGet(pair.Key, out ItemInfo item))
                    {
                        errors.Add($"{id}: cost item \"{pair.Key}\" is not an item");
                        continue;
                    }

                    cost[item] = pair.Value;
                }
            }
            
            if (cost.Count > 0 && json.BuildTime <= 0)
            {
                errors.Add($"{id}: has a cost but buildTime must be > 0");
                continue;
            }
            
            StorageInfo storage = null;
            if (json.Storage != null)
            {
                if (json.Storage.Capacity <= 0)
                {
                    errors.Add($"{id}: storage capacity must be > 0");
                    continue;
                }
                storage = new StorageInfo(json.Storage.Capacity);
            }

            if (json.Workers < 0)
            {
                errors.Add($"{id}: workers must be >= 0");
            }
            
            
            StructureInfo.Register(new StructureInfo(id, kind, json.BlocksMovement, size, json.MaxHp, sprite, harvest, storage, cost, json.BuildTime, json.Workers, parts));
        }
        
    }
    
    private static void LoadRooms(List<string> errors)
    {
        string text = FileAccess.GetFileAsString("res://data/rooms.json");
        Dictionary<string, RoomJson> raw = JsonSerializer.Deserialize<Dictionary<string, RoomJson>>(text, Options);

        foreach (KeyValuePair<string, RoomJson> entry in raw)
        {
            string id = entry.Key;
            RoomJson json = entry.Value;

            List<StructureInfo> core = new List<StructureInfo>();
            foreach (string furnitureId in json.Core ?? new List<string>())
            {
                if (!StructureInfo.TryGet(furnitureId, out StructureInfo furniture))
                {
                    errors.Add($"{id}: core furniture \"{furnitureId}\" is not a structure");
                    continue;
                }
                core.Add(furniture);
                furniture.IsCore = true;
            }

            CraftInfo craft = null;
            if (json.Craft != null)
            {
                craft = LoadCraft(id, json.Craft, core, errors);
                if (craft == null)
                {
                    continue;
                }
            }

            RoomTypeInfo.Register(new RoomTypeInfo(id, core, craft));
        }
    }
    
    private static CraftInfo LoadCraft(string id, CraftJson json, List<StructureInfo> core, List<string> errors)
    {
        if (!StructureInfo.TryGet(json.Station ?? "", out StructureInfo station) || !core.Contains(station))
        {
            errors.Add($"{id}: craft station \"{json.Station}\" must be one of the room's core furniture");
            return null;
        }
        if (json.Time <= 0)
        {
            errors.Add($"{id}: craft time must be > 0");
            return null;
        }

        Dictionary<ItemInfo, int> inputs = ReadItems(id, "input", json.Inputs, errors);
        Dictionary<ItemInfo, int> outputs = ReadItems(id, "output", json.Outputs, errors);
        if (inputs == null || outputs == null || outputs.Count == 0)
        {
            errors.Add($"{id}: craft needs at least one output");
            return null;
        }
        return new CraftInfo(station, inputs, outputs, json.Time);
    }
    
    private static Dictionary<ItemInfo, int> ReadItems(string id, string what, Dictionary<string, int> raw, List<string> errors)
    {
        Dictionary<ItemInfo, int> items = new Dictionary<ItemInfo, int>();
        foreach (KeyValuePair<string, int> pair in raw ?? new Dictionary<string, int>())
        {
            if (!ItemInfo.TryGet(pair.Key, out ItemInfo item) || pair.Value <= 0)
            {
                errors.Add($"{id}: craft {what} \"{pair.Key}\" must be an item with amount > 0");
                return null;
            }
            items[item] = pair.Value;
        }
        return items;
    }

}