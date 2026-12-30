namespace CTF.Application.Maps;

public class MapCollection
{
    private Map[] _maps = [];

    public MapCollection(string mapsPath)
    {
        LoadFromDirectory(mapsPath);
    }

    public int Count => _maps.Length;
    public IReadOnlyList<IMap> GetAll() => _maps;
    public IEnumerable<IMap> GetAll(string findBy)
    {
        foreach (Map map in _maps)
        {
            if (map.Name.StartsWith(findBy, StringComparison.OrdinalIgnoreCase))
                yield return map;
        }
    }

    public Result<IMap> GetById(int id)
    {
        if (id < 0 || id >= Count)
            return Result.Failure(Messages.InvalidMap);

        Map map = _maps[id];
        return Result.Success<IMap>(map);
    }

    public Result<IMap> GetByName(string mapName)
    {
        Map? map = _maps
            .FirstOrDefault(map => map.Name.Equals(mapName, StringComparison.OrdinalIgnoreCase));

        return map is null ?
            Result.Failure(Messages.MapNotFound) :
            Result.Success<IMap>(map);
    }

    public IMap GetNext(IMap current)
    {
        int nextMapId = (current.Id + 1) % Count;
        return GetById(nextMapId).Data;
    }

    private class Map : IMap
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
    }

    private void LoadFromDirectory(string mapsPath)
    {
        var random = new Random();
        string[] names = Directory.GetFiles(mapsPath);
        random.Shuffle(names);
        _maps = new Map[names.Length];
        for (int i = 0; i < names.Length; i++)
        {
            var map = new Map
            {
                Id = i,
                Name = Path.GetFileNameWithoutExtension(names[i])
            };
            _maps[i] = map;
        }
    }
}
