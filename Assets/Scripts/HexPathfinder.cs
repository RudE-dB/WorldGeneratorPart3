using System;
using System.Collections.Generic;

/// <summary>Coût pour passer de 'from' à 'to'. Retourner float.PositiveInfinity = infranchissable.</summary>
public delegate float MoveCostFunc(Tile from, Tile to);

/// <summary>
/// A* et Dijkstra sur HexGrid. Les buffers sont réutilisés entre les appels (peu d'allocations).
/// Une instance n'est PAS thread-safe : une instance par thread.
/// </summary>
public class HexPathfinder
{
    readonly HexGrid grid;
    readonly MinHeap open = new MinHeap();
    readonly Dictionary<HexCoord, float> gScore = new Dictionary<HexCoord, float>();
    readonly Dictionary<HexCoord, HexCoord> cameFrom = new Dictionary<HexCoord, HexCoord>();

    /// <summary>Plus petit coût de déplacement possible (sert à l'heuristique, garder <= au vrai minimum).</summary>
    public float MinStepCost = 1f;

    public HexPathfinder(HexGrid grid) { this.grid = grid; }

    public static float DefaultCost(Tile from, Tile to)
    {
        return to.Walkable ? to.MoveCost : float.PositiveInfinity;
    }

    /// <summary>
    /// A* : remplit 'path' avec start..goal (inclus). Retourne false si aucun chemin.
    /// </summary>
    public bool FindPath(HexCoord start, HexCoord goal, List<HexCoord> path, MoveCostFunc cost = null)
    {
        path.Clear();
        if (!grid.Contains(start) || !grid.Contains(goal)) return false;
        cost = cost ?? DefaultCost;

        if (start == goal) { path.Add(start); return true; }

        open.Clear();
        gScore.Clear();
        cameFrom.Clear();

        gScore[start] = 0f;
        open.Push(start, 0f, Heuristic(start, goal));

        while (open.Pop(out HexCoord current, out float g))
        {
            // entrée obsolète (une meilleure a été trouvée depuis)
            if (g > gScore[current]) continue;

            if (current == goal)
            {
                Reconstruct(start, goal, path);
                return true;
            }

            Tile currentTile = grid.GetTile(current);
            for (int d = 0; d < 6; d++)
            {
                HexCoord n = current.Neighbor(d);
                if (!grid.TryGetTile(n, out Tile nextTile)) continue;

                float step = cost(currentTile, nextTile);
                if (float.IsPositiveInfinity(step) || step < 0f) continue;

                float ng = g + step;
                if (gScore.TryGetValue(n, out float old) && ng >= old) continue;

                gScore[n] = ng;
                cameFrom[n] = current;
                open.Push(n, ng, ng + Heuristic(n, goal));
            }
        }
        return false;
    }

    /// <summary>
    /// Dijkstra borné : toutes les cases atteignables avec un budget maxCost.
    /// result[coord] = coût minimal pour l'atteindre. Idéal pour afficher la portée de déplacement.
    /// </summary>
    public void GetReachable(HexCoord start, float maxCost, Dictionary<HexCoord, float> result, MoveCostFunc cost = null)
    {
        result.Clear();
        if (!grid.Contains(start)) return;
        cost = cost ?? DefaultCost;

        open.Clear();
        result[start] = 0f;
        open.Push(start, 0f, 0f);

        while (open.Pop(out HexCoord current, out float g))
        {
            if (g > result[current]) continue;

            Tile currentTile = grid.GetTile(current);
            for (int d = 0; d < 6; d++)
            {
                HexCoord n = current.Neighbor(d);
                if (!grid.TryGetTile(n, out Tile nextTile)) continue;

                float step = cost(currentTile, nextTile);
                if (float.IsPositiveInfinity(step) || step < 0f) continue;

                float ng = g + step;
                if (ng > maxCost) continue;
                if (result.TryGetValue(n, out float old) && ng >= old) continue;

                result[n] = ng;
                open.Push(n, ng, ng);
            }
        }
    }

    float Heuristic(HexCoord a, HexCoord b) => HexCoord.Distance(a, b) * MinStepCost;

    void Reconstruct(HexCoord start, HexCoord goal, List<HexCoord> path)
    {
        HexCoord c = goal;
        path.Add(c);
        while (c != start)
        {
            c = cameFrom[c];
            path.Add(c);
        }
        path.Reverse();
    }

    // ------------------------------------------------------------------
    // Tas binaire min (Unity n'a pas System.Collections.Generic.PriorityQueue)
    // ------------------------------------------------------------------
    sealed class MinHeap
    {
        struct Entry { public HexCoord coord; public float g; public float f; }

        Entry[] a = new Entry[128];
        int n;

        public void Clear() { n = 0; }

        public void Push(HexCoord c, float g, float f)
        {
            if (n == a.Length) Array.Resize(ref a, n * 2);
            int i = n++;
            while (i > 0)
            {
                int p = (i - 1) / 2;
                if (a[p].f <= f) break;
                a[i] = a[p];
                i = p;
            }
            a[i] = new Entry { coord = c, g = g, f = f };
        }

        public bool Pop(out HexCoord c, out float g)
        {
            if (n == 0) { c = default; g = 0f; return false; }

            Entry top = a[0];
            c = top.coord;
            g = top.g;

            Entry last = a[--n];
            if (n > 0)
            {
                int i = 0;
                while (true)
                {
                    int l = 2 * i + 1;
                    if (l >= n) break;
                    int r = l + 1;
                    int m = (r < n && a[r].f < a[l].f) ? r : l;
                    if (a[m].f >= last.f) break;
                    a[i] = a[m];
                    i = m;
                }
                a[i] = last;
            }
            return true;
        }
    }
}
