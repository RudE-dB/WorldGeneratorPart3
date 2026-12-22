using System;
using UnityEngine;

public enum HexPlane { XZ, XY }

/// <summary>
/// Conversion hex <-> monde pour des hexagones POINTE EN HAUT.
/// size = rayon (centre -> sommet). Largeur = sqrt(3)*size, hauteur = 2*size.
/// XZ : sol 3D (Y vers le haut). XY : jeu 2D.
/// </summary>
[Serializable]
public struct HexLayout
{
    public float size;
    public Vector3 origin;
    public HexPlane plane;

    static readonly float Sqrt3 = Mathf.Sqrt(3f);

    public HexLayout(float size, Vector3 origin, HexPlane plane = HexPlane.XZ)
    {
        this.size = size;
        this.origin = origin;
        this.plane = plane;
    }

    public float Width => Sqrt3 * size;
    public float Height => 2f * size;

    public Vector3 ToWorld(HexCoord h)
    {
        float a = size * Sqrt3 * (h.q + h.r * 0.5f);
        float b = size * 1.5f * h.r;
        return origin + Map(a, b);
    }

    public HexCoord ToHex(Vector3 world)
    {
        Vector3 p = world - origin;
        float a = p.x;
        float b = plane == HexPlane.XZ ? p.z : p.y;

        float q = (Sqrt3 / 3f * a - b / 3f) / size;
        float r = (2f / 3f * b) / size;
        return HexCoord.Round(q, r);
    }

    /// <summary>Sommet i (0..5) de l'hexagone. Pratique pour Gizmos ou génération de mesh.</summary>
    public Vector3 Corner(HexCoord h, int i)
    {
        float angle = Mathf.Deg2Rad * (60f * i + 30f);
        return ToWorld(h) + Map(size * Mathf.Cos(angle), size * Mathf.Sin(angle));
    }

    Vector3 Map(float a, float b)
    {
        return plane == HexPlane.XZ ? new Vector3(a, 0f, b) : new Vector3(a, b, 0f);
    }
}
