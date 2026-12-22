using System;
using System.Collections.Generic;

/// <summary>
/// Adapte cette classe à ton Tile existant : il faut juste un champ Coord.
/// </summary>
/*public class Tile
{
    public HexCoord Coord { get; internal set; }
    public bool Walkable = true;
    public float MoveCost = 1f;   // doit rester >= 1 pour que l'heuristique A* soit admissible
}*/

/// <summary>Carte hexagonale : Dictionary de tuiles indexé par coordonnée axiale.</summary>
public class HexGrid
{
    readonly Dictionary<HexCoord, Tile> tiles = new Dictionary<HexCoord, Tile>();

    public int Count => tiles.Count;
    public IEnumerable<Tile> All => tiles.Values;

    public bool Contains(HexCoord c) => tiles.ContainsKey(c);
    public bool TryGetTile(HexCoord c, out Tile tile) => tiles.TryGetValue(c, out tile);
    public Tile GetTile(HexCoord c) => tiles.TryGetValue(c, out var t) ? t : null;

    public Tile Add(HexCoord c, Tile tile)
    {
        tile.Coord = c;
        tiles[c] = tile;
        return tile;
    }

    public bool Remove(HexCoord c) => tiles.Remove(c);

    /// <summary>Remplit buffer avec les voisins EXISTANTS (gère les bords). Retourne leur nombre.</summary>
    public int GetNeighbors(HexCoord c, List<Tile> buffer)
    {
        buffer.Clear();
        for (int d = 0; d < 6; d++)
            if (tiles.TryGetValue(c.Neighbor(d), out var t))
                buffer.Add(t);
        return buffer.Count;
    }

    // ---------- Fabriques ----------

    /// <summary>Carte rectangulaire width x height (équivalent de ton ancien Tile[x, y]).</summary>
    public static HexGrid CreateRectangle(int width, int height, Func<HexCoord, Tile> factory)
    {
        var grid = new HexGrid();
        for (int row = 0; row < height; row++)
            for (int col = 0; col < width; col++)
            {
                var c = HexCoord.FromOffset(col, row);
                grid.Add(c, factory(c));
            }
        return grid;
    }

    /// <summary>Carte en forme d'hexagone de rayon donné, centrée sur (0,0).</summary>
    public static HexGrid CreateHexagon(int radius, Func<HexCoord, Tile> factory)
    {
        var grid = new HexGrid();
        var list = new List<HexCoord>();
        HexCoord.Range(HexCoord.Zero, radius, list);
        foreach (var c in list) grid.Add(c, factory(c));
        return grid;
    }

    /// <summary>Migration directe de ton ancien tableau. Les entrées null deviennent des trous.</summary>
    public static HexGrid FromArray(Tile[,] old)
    {
        var grid = new HexGrid();
        for (int x = 0; x < old.GetLength(0); x++)
            for (int y = 0; y < old.GetLength(1); y++)
                if (old[x, y] != null)
                    grid.Add(HexCoord.FromOffset(x, y), old[x, y]);
        return grid;
    }
}
