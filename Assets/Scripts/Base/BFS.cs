using System;
using System.Collections.Generic;
using UnityEngine;

// Grid search for the building grid (one cell = one block, 6-directional movement).
//
// Two ways to use it:
//   1. Static, from any script:  BFS.Explore(start, range, BFS.WallsOf(builder))
//   2. Instance, on an object with a BFS component (e.g. the generator): bfs.ExploreSpace(...)
//
// "Distance" / "depth" everywhere means path length: steps walked around walls, not straight-line distance.
public class BFS : MonoBehaviour
{
    public Builder builder;

    // Cells at or below this Y are solid ground.
    public const int GroundLevel = -1;

    public static readonly Vector3Int[] Directions =
    {
        Vector3Int.right,
        Vector3Int.left,
        Vector3Int.up,
        Vector3Int.down,
        new Vector3Int(0, 0, 1),
        new Vector3Int(0, 0, -1)
    };

    // ------------------------------------------------------------------
    // Result type
    // ------------------------------------------------------------------

    public class SearchResult
    {
        // Every cell reached, start included.
        public readonly HashSet<Vector3Int> Cells = new HashSet<Vector3Int>();

        // Steps from start to each reached cell (start = 0).
        public readonly Dictionary<Vector3Int, int> Distance = new Dictionary<Vector3Int, int>();

        // False if the space continues past maxDepth (it's open / bigger than the range).
        public bool Enclosed { get; internal set; } = true;

        public int Count => Cells.Count;
        public bool Contains(Vector3Int cell) => Cells.Contains(cell);
    }

    // ------------------------------------------------------------------
    // Static core: usable from any script
    // ------------------------------------------------------------------

    // Spreads from start through every cell that isBlocked says is free, up to maxDepth steps.
    // stopWhenOpen: stop as soon as the space turns out to be open (faster when you only need
    //               "enclosed or not"; Cells is then incomplete).
    // If start itself is blocked (inside a wall or the ground), the result is empty and Enclosed is false.
    public static SearchResult Explore(Vector3Int start, int maxDepth, Func<Vector3Int, bool> isBlocked,
        bool stopWhenOpen = false)
    {
        SearchResult result = new SearchResult();
        if (isBlocked(start))
        {
            result.Enclosed = false;
            return result;
        }

        maxDepth = Mathf.Max(0, maxDepth);

        Queue<Vector3Int> queue = new Queue<Vector3Int>();
        queue.Enqueue(start);
        result.Cells.Add(start);
        result.Distance[start] = 0;

        while (queue.Count > 0)
        {
            Vector3Int current = queue.Dequeue();
            int depth = result.Distance[current];

            foreach (Vector3Int direction in Directions)
            {
                Vector3Int neighbor = current + direction;

                if (result.Cells.Contains(neighbor) || isBlocked(neighbor))
                    continue;

                // A free cell exists past the range: the space is open
                if (depth + 1 > maxDepth)
                {
                    result.Enclosed = false;
                    if (stopWhenOpen)
                        return result;
                    continue;
                }

                result.Cells.Add(neighbor);
                result.Distance[neighbor] = depth + 1;
                queue.Enqueue(neighbor);
            }
        }

        return result;
    }

    // All solid cells connected to start (e.g. every metal block touching this one).
    // Returns an empty set if start isn't solid.
    public static HashSet<Vector3Int> FindConnected(Vector3Int start, Func<Vector3Int, bool> isSolid,
        int maxDepth = int.MaxValue)
    {
        return Explore(start, maxDepth, cell => !isSolid(cell)).Cells;
    }

    // Wall rule for the player's buildings: metal blocks and the ground.
    public static Func<Vector3Int, bool> WallsOf(Builder builder)
    {
        return cell => builder.placedBlocks.Contains(cell) || cell.y <= GroundLevel;
    }

    // World position -> grid cell.
    public static Vector3Int ToCell(Vector3 worldPosition)
    {
        return Vector3Int.RoundToInt(worldPosition);
    }

    // ------------------------------------------------------------------
    // Instance shortcuts: use this component's builder for walls
    // ------------------------------------------------------------------

    public bool IsWall(Vector3Int cell)
    {
        return builder.placedBlocks.Contains(cell) || cell.y <= GroundLevel;
    }

    // Every free cell within maxDepth steps of start (for heat, oxygen, ...).
    public SearchResult Spread(Vector3Int start, int maxDepth)
    {
        return Explore(start, maxDepth, IsWall);
    }

    // Enclosure check. enclosed = true means Cells is the complete room;
    // false means the room is open or larger than maxDepth, and the cells are incomplete.
    public HashSet<Vector3Int> ExploreSpace(Vector3Int start, int maxDepth, out bool enclosed)
    {
        SearchResult result = Explore(start, maxDepth, IsWall, stopWhenOpen: true);
        enclosed = result.Enclosed;
        return result.Cells;
    }

    public bool IsEnclosed(Vector3Int start, int maxDepth = 20)
    {
        ExploreSpace(start, maxDepth, out bool enclosed);
        return enclosed;
    }

    // Every metal block connected to the block at start.
    public List<Vector3Int> FindConnectedBlocks(Vector3Int start)
    {
        return new List<Vector3Int>(FindConnected(start, builder.placedBlocks.Contains));
    }

    public List<Vector3Int> FindConnectedBlocks(int x, int y, int z)
    {
        return FindConnectedBlocks(new Vector3Int(x, y, z));
    }
}
