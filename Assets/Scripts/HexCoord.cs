using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Coordonnée hexagonale AXIALE (q, r). s = -q - r est implicite (coordonnées cubiques).
/// Struct immuable : utilisable comme clé de Dictionary sans allocation.
/// </summary>
[Serializable]
public struct HexCoord : IEquatable<HexCoord>
{
    public int q;
    public int r;

    public HexCoord(int q, int r) { this.q = q; this.r = r; }

    public int s => -q - r;

    public static readonly HexCoord Zero = new HexCoord(0, 0);

    /// <summary>6 directions, dans l'ordre : elles tournent autour de l'hexagone.</summary>
    public static readonly HexCoord[] Directions =
    {
        new HexCoord(+1,  0), new HexCoord(+1, -1), new HexCoord( 0, -1),
        new HexCoord(-1,  0), new HexCoord(-1, +1), new HexCoord( 0, +1),
    };

    public HexCoord Neighbor(int direction)
    {
        return this + Directions[((direction % 6) + 6) % 6];
    }

    // ---------- Opérateurs ----------
    public static HexCoord operator +(HexCoord a, HexCoord b) => new HexCoord(a.q + b.q, a.r + b.r);
    public static HexCoord operator -(HexCoord a, HexCoord b) => new HexCoord(a.q - b.q, a.r - b.r);
    public static HexCoord operator *(HexCoord a, int k) => new HexCoord(a.q * k, a.r * k);
    public static bool operator ==(HexCoord a, HexCoord b) => a.q == b.q && a.r == b.r;
    public static bool operator !=(HexCoord a, HexCoord b) => !(a == b);

    public bool Equals(HexCoord other) => this == other;
    public override bool Equals(object obj) => obj is HexCoord h && this == h;
    public override int GetHashCode() => HashCode.Combine(q, r);
    public override string ToString() => $"({q}, {r})";

    // ---------- Distance ----------
    public static int Distance(HexCoord a, HexCoord b)
    {
        int dq = a.q - b.q;
        int dr = a.r - b.r;
        return (Mathf.Abs(dq) + Mathf.Abs(dr) + Mathf.Abs(dq + dr)) / 2;
    }

    public int DistanceTo(HexCoord other) => Distance(this, other);

    // ---------- Arrondi (pixel -> hex) ----------
    public static HexCoord Round(float fq, float fr)
    {
        float fs = -fq - fr;
        int rq = Mathf.RoundToInt(fq);
        int rr = Mathf.RoundToInt(fr);
        int rs = Mathf.RoundToInt(fs);

        float dq = Mathf.Abs(rq - fq);
        float dr = Mathf.Abs(rr - fr);
        float ds = Mathf.Abs(rs - fs);

        if (dq > dr && dq > ds) rq = -rr - rs;
        else if (dr > ds) rr = -rq - rs;

        return new HexCoord(rq, rr);
    }

    // ---------- Rotations de 60° autour de l'origine ----------
    public HexCoord RotateRight() => new HexCoord(-r, -s);   // (q,r,s) -> (-r,-s,-q)
    public HexCoord RotateLeft() => new HexCoord(-s, -q);    // (q,r,s) -> (-s,-q,-r)

    // ---------- Formes (remplissent une liste fournie : zéro allocation) ----------

    /// <summary>Tous les hex à distance <= radius (disque plein).</summary>
    public static void Range(HexCoord center, int radius, List<HexCoord> result)
    {
        result.Clear();
        for (int dq = -radius; dq <= radius; dq++)
        {
            int rMin = Mathf.Max(-radius, -dq - radius);
            int rMax = Mathf.Min(radius, -dq + radius);
            for (int dr = rMin; dr <= rMax; dr++)
                result.Add(new HexCoord(center.q + dq, center.r + dr));
        }
    }

    /// <summary>Anneau : hex exactement à distance radius.</summary>
    public static void Ring(HexCoord center, int radius, List<HexCoord> result)
    {
        result.Clear();
        if (radius == 0) { result.Add(center); return; }

        HexCoord h = center + Directions[4] * radius;
        for (int side = 0; side < 6; side++)
            for (int i = 0; i < radius; i++)
            {
                result.Add(h);
                h = h.Neighbor(side);
            }
    }

    /// <summary>Ligne droite de a à b (inclus). Utile pour lignes de vue.</summary>
    public static void Line(HexCoord a, HexCoord b, List<HexCoord> result)
    {
        result.Clear();
        int n = Distance(a, b);
        // léger décalage pour éviter les cas d'égalité pile sur une arête
        const float e1 = 1e-6f, e2 = 2e-6f;
        for (int i = 0; i <= n; i++)
        {
            float t = n == 0 ? 0f : (float)i / n;
            float fq = Mathf.Lerp(a.q, b.q, t) + e1;
            float fr = Mathf.Lerp(a.r, b.r, t) + e2;
            result.Add(Round(fq, fr));
        }
    }

    // ---------- Conversion avec l'ancien tableau Tile[x, y] (offset "odd-r") ----------

    /// <summary>Ancien indice [col, row] -> axial. Lignes impaires décalées à droite.</summary>
    public static HexCoord FromOffset(int col, int row)
    {
        return new HexCoord(col - (row - (row & 1)) / 2, row);
    }

    /// <summary>Axial -> ancien indice (col, row).</summary>
    public Vector2Int ToOffset()
    {
        return new Vector2Int(q + (r - (r & 1)) / 2, r);
    }
}
