using Godot;
using Godot.Collections;
using MagicFarmer.custom_resources;
using RPG.scripts.helper_classes.save_data;

namespace MagicFarmer.scripts.helper_classes.save_data;

public class TileMapSaveData : AbcSave
{
    private const string RecordDictionaryKey = "RecordDictionary";
    
    public Dictionary<string, Dictionary<string, Array<CellRecord>>> Records = new();
    
protected override Dictionary DataToSave()
{
    var serializedLevels = new Dictionary();

    foreach (var (levelUid, layers) in Records)
    {
        var serializedLayers = new Dictionary();

        foreach (var (layerName, cells) in layers)
        {
            var serializedCells = new Array();
            foreach (var cell in cells)
            {
                // Store each CellRecord as a simple primitive Dictionary or Array
                serializedCells.Add(new Dictionary
                {
                    { "coords", cell.Coords },
                    { "terrainSet", cell.TerrainSet },
                    { "terrain", cell.Terrain }
                });
            }
            serializedLayers[layerName] = serializedCells;
        }
        serializedLevels[levelUid] = serializedLayers;
    }

    return new Dictionary
    {
        { RecordDictionaryKey, serializedLevels }
    };
}

protected override Error DataFromSave(Dictionary data)
{
    var error = VerifySave(data);
    if (error != Error.Ok) return error;

    try
    {
        Records.Clear();
        var serializedLevels = data[RecordDictionaryKey].AsGodotDictionary();

        foreach (var levelKey in serializedLevels.Keys)
        {
            string levelUid = levelKey.AsString();
            var serializedLayers = serializedLevels[levelKey].AsGodotDictionary();
            var layers = new Dictionary<string, Array<CellRecord>>();

            foreach (var layerKey in serializedLayers.Keys)
            {
                string layerName = layerKey.AsString();
                var serializedCells = serializedLayers[layerKey].AsGodotArray();
                var cells = new Array<CellRecord>();

                foreach (var cellVariant in serializedCells)
                {
                    var cellDict = cellVariant.AsGodotDictionary();
                    cells.Add(new CellRecord
                    {
                        Coords = cellDict["coords"].AsVector2I(),
                        TerrainSet = cellDict["terrainSet"].AsInt32(),
                        Terrain = cellDict["terrain"].AsInt32()
                    });
                }
                layers[layerName] = cells;
            }
            Records[levelUid] = layers;
        }

        return Error.Ok;
    }
    catch
    {
        return Error.ParseError;
    }
}

    protected override Error VerifySave(Dictionary data)
    {
        if (data == null || !data.ContainsKey(RecordDictionaryKey))
        {
            return Error.InvalidData;
        }
        
        return Error.Ok;
    }
}