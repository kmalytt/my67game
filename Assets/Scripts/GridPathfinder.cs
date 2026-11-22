using System.Collections.Generic;
using UnityEngine;

// Пошук шляху A* по клітинках 1×1 (сітка тайлів) з перевіркою колайдерів (дерева, будинок, вода).
public static class GridPathfinder
{
    const int MaxExpanded = 6000;
    static readonly Vector2 CellProbe = new Vector2(0.62f, 0.4f);   // розмір «ніг» персонажа
    static readonly Vector2 FeetOffset = new Vector2(0f, 0.16f);    // колайдер гравця трохи вище за точку опори
    static readonly Vector2Int[] Dirs =
    {
        new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1),
        new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1),
    };

    static readonly Dictionary<Vector2Int, bool> walkCache = new Dictionary<Vector2Int, bool>();
    static readonly List<Collider2D> hits = new List<Collider2D>();
    static GameObject self;

    static Vector2 Center(Vector2Int c) => new Vector2(c.x + 0.5f, c.y + 0.5f);
    static Vector2Int CellOf(Vector2 p) => new Vector2Int(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y));

    static bool Walkable(Vector2Int c)
    {
        if (walkCache.TryGetValue(c, out bool w)) return w;
        w = Free(Center(c), CellProbe);
        walkCache[c] = w;
        return w;
    }

    static bool Free(Vector2 center, Vector2 size)
    {
        var filter = new ContactFilter2D();
        filter.useTriggers = false;
        filter.useLayerMask = false;
        int n = Physics2D.OverlapBox(center + FeetOffset, size, 0f, filter, hits);
        for (int i = 0; i < n; i++)
        {
            var h = hits[i];
            if (h == null || h.isTrigger) continue;
            if (self != null && (h.gameObject == self || h.transform.IsChildOf(self.transform))) continue;
            return false;
        }
        return true;
    }

    // Чи можна пройти по прямій (персонаж розміром з «ноги»)
    static bool ClearLine(Vector2 from, Vector2 to)
    {
        Vector2 d = to - from;
        float len = d.magnitude;
        if (len < 0.01f) return true;
        int steps = Mathf.CeilToInt(len / 0.25f);
        for (int i = 1; i <= steps; i++)
        {
            if (!Free(Vector2.Lerp(from, to, i / (float)steps), new Vector2(0.6f, 0.3f))) return false;
        }
        return true;
    }

    public static bool FindPath(Vector2 start, Vector2 goal, GameObject mover, List<Vector2> result)
    {
        result.Clear();
        self = mover;
        walkCache.Clear();

        // Пряма лінія вільна — йдемо одразу
        if (Free(goal, new Vector2(0.6f, 0.3f)) && ClearLine(start, goal))
        {
            result.Add(goal);
            return true;
        }

        var s = CellOf(start);
        var g = CellOf(goal);
        bool goalFree = Walkable(g);
        if (!goalFree)
        {
            // Ціль зайнята (дерево, будинок) — найближча вільна клітинка поруч
            Vector2Int best = g; float bestScore = float.MaxValue; bool found = false;
            for (int r = 1; r <= 3 && !found; r++)
                for (int dx = -r; dx <= r; dx++)
                    for (int dy = -r; dy <= r; dy++)
                    {
                        if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) != r) continue;
                        var c = new Vector2Int(g.x + dx, g.y + dy);
                        if (!Walkable(c)) continue;
                        float score = Vector2.Distance(Center(c), goal) * 2f + Vector2.Distance(Center(c), start) * 0.1f;
                        if (score < bestScore) { bestScore = score; best = c; found = true; }
                    }
            if (!found) return false;
            g = best;
        }

        var open = new List<Vector2Int> { s };
        var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        var gScore = new Dictionary<Vector2Int, float> { [s] = 0f };
        var fScore = new Dictionary<Vector2Int, float> { [s] = H(s, g) };
        var closed = new HashSet<Vector2Int>();
        int expanded = 0;

        while (open.Count > 0 && expanded < MaxExpanded)
        {
            int bi = 0;
            for (int i = 1; i < open.Count; i++) if (fScore[open[i]] < fScore[open[bi]]) bi = i;
            var cur = open[bi];
            open.RemoveAt(bi);
            if (cur == g)
            {
                Build(cameFrom, cur, start, goalFree ? goal : Center(g), result);
                return true;
            }
            closed.Add(cur);
            expanded++;

            foreach (var d in Dirs)
            {
                var nb = cur + d;
                if (closed.Contains(nb)) continue;
                if (nb != s && !Walkable(nb)) continue;
                if (d.x != 0 && d.y != 0 && (!Walkable(new Vector2Int(cur.x + d.x, cur.y)) || !Walkable(new Vector2Int(cur.x, cur.y + d.y)))) continue;
                float tentative = gScore[cur] + (d.x != 0 && d.y != 0 ? 1.4142f : 1f);
                if (gScore.TryGetValue(nb, out float old) && tentative >= old) continue;
                cameFrom[nb] = cur;
                gScore[nb] = tentative;
                fScore[nb] = tentative + H(nb, g);
                if (!open.Contains(nb)) open.Add(nb);
            }
        }
        return false;
    }

    static float H(Vector2Int a, Vector2Int b)
    {
        int dx = Mathf.Abs(a.x - b.x), dy = Mathf.Abs(a.y - b.y);
        return Mathf.Max(dx, dy) + 0.4142f * Mathf.Min(dx, dy);
    }

    static void Build(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int cur, Vector2 start, Vector2 finalPoint, List<Vector2> result)
    {
        var cells = new List<Vector2Int> { cur };
        while (cameFrom.TryGetValue(cur, out var prev)) { cur = prev; cells.Add(cur); }
        cells.Reverse();
        var raw = new List<Vector2>();
        for (int i = 1; i < cells.Count; i++) raw.Add(Center(cells[i]));
        if (raw.Count == 0) raw.Add(finalPoint); else raw[raw.Count - 1] = finalPoint;

        // Згладжування: пропускаємо проміжні точки, якщо до дальшої можна пройти по прямій
        Vector2 from = start;
        int idx = 0;
        while (idx < raw.Count)
        {
            int far = idx;
            for (int j = Mathf.Min(raw.Count - 1, idx + 12); j > idx; j--)
            {
                if (ClearLine(from, raw[j])) { far = j; break; }
            }
            result.Add(raw[far]);
            from = raw[far];
            idx = far + 1;
        }
    }
}
