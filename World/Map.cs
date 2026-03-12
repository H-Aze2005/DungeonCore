using System;
using System.Collections.Generic;
using DungeonCore.Core;

namespace DungeonCore.World;

public class Map
{
    private readonly Dictionary<(int, int), Chunk> _chunks = new();
    private readonly PerlinNoise _terrainNoise;
    private readonly PerlinNoise _objectNoise;
    private readonly PerlinNoise _landmarkNoise;

    public Map(int seed = 0)
    {
        _terrainNoise  = new PerlinNoise(seed);
        _objectNoise   = new PerlinNoise(seed + 1);
        _landmarkNoise = new PerlinNoise(seed + 2);
    }

    // ── Public tile API (world tile coords) ───────────────────────────────

    public Tile GetTile(int x, int y)
    {
        var chunk = GetOrCreateChunk(TileToChunk(x), TileToChunk(y));
        return chunk.GetTile(LocalCoord(x), LocalCoord(y));
    }

    public void SetTile(int x, int y, Tile tile)
    {
        var chunk = GetOrCreateChunk(TileToChunk(x), TileToChunk(y));
        chunk.SetTile(LocalCoord(x), LocalCoord(y), tile);
    }

    public bool IsPassable(int x, int y)
        => GetTile(x, y).IsPassable;

    // ── Chunk streaming ───────────────────────────────────────────────────

    /// <summary>
    /// Call every frame with the player's current tile position.
    /// Generates nearby chunks and unloads distant ones.
    /// </summary>
    public void UpdateChunks(int playerTileX, int playerTileY)
    {
        int cx    = TileToChunk(playerTileX);
        int cy    = TileToChunk(playerTileY);
        int load   = Constants.ChunkLoadRadius;
        int unload = Constants.ChunkUnloadRadius;

        // Load chunks within radius
        for (int dy = -load; dy <= load; dy++)
            for (int dx = -load; dx <= load; dx++)
                GetOrCreateChunk(cx + dx, cy + dy);

        // Unload chunks outside unload radius
        var toRemove = new List<(int, int)>();
        foreach (var key in _chunks.Keys)
        {
            (int kx, int ky) = key;
            if (Math.Abs(kx - cx) > unload || Math.Abs(ky - cy) > unload)
                toRemove.Add(key);
        }
        foreach (var key in toRemove)
            _chunks.Remove(key);
    }

    /// <summary>All currently loaded chunks, for the renderer to iterate.</summary>
    public IEnumerable<Chunk> LoadedChunks => _chunks.Values;

    // ── Internals ─────────────────────────────────────────────────────────

    private Chunk GetOrCreateChunk(int chunkX, int chunkY)
    {
        var key = (chunkX, chunkY);
        if (!_chunks.TryGetValue(key, out var chunk))
        {
            chunk = new Chunk(chunkX, chunkY);
            GenerateChunk(chunk);
            _chunks[key] = chunk;
        }
        return chunk;
    }

    private void GenerateChunk(Chunk chunk)
    {
        const float scale      = 0.07f;
        const float scale2     = 0.18f;
        const float octave2Mix = 0.35f;

        const float objScale       = 0.15f;
        const float objScale2      = 0.30f;
        const float objOctave2Mix  = 0.40f;
        const float rock1Threshold = 0.72f;
        const float rock2Threshold = 0.68f;

        // WorldStone — rare scattered landmarks plus a guaranteed one at world origin
        const float wsScale     = 0.08f;
        const float wsThreshold = 0.86f;

        int originX = chunk.ChunkX * Constants.ChunkSize;
        int originY = chunk.ChunkY * Constants.ChunkSize;

        for (int ly = 0; ly < Constants.ChunkSize; ly++)
        {
            for (int lx = 0; lx < Constants.ChunkSize; lx++)
            {
                int wx = originX + lx;
                int wy = originY + ly;

                // Terrain
                float t = _terrainNoise.Sample(wx * scale,  wy * scale)  * (1f - octave2Mix)
                        + _terrainNoise.Sample(wx * scale2, wy * scale2) * octave2Mix;

                Tile ground = t < Constants.WaterThreshold ? Tile.Water : Tile.Grass;
                chunk.SetTile(lx, ly, ground);

                if (!ground.IsPassable) continue;

                // WorldStone — guaranteed at world origin, rare elsewhere
                if ((wx == 0 && wy == 0) ||
                    _landmarkNoise.Sample(wx * wsScale, wy * wsScale) > wsThreshold)
                {
                    chunk.SetTile(lx, ly, Tile.WorldStone);
                    continue;
                }

                // Rocks
                float o = _objectNoise.Sample(wx * objScale,  wy * objScale)  * (1f - objOctave2Mix)
                        + _objectNoise.Sample(wx * objScale2, wy * objScale2) * objOctave2Mix;

                if      (o > rock1Threshold) chunk.SetTile(lx, ly, Tile.Rock);
                else if (o > rock2Threshold) chunk.SetTile(lx, ly, Tile.Rock2);
            }
        }
    }

    // Floor division — handles negative tile coords correctly
    private static int TileToChunk(int tile)
        => (int)Math.Floor(tile / (float)Constants.ChunkSize);

    private static int LocalCoord(int tile)
    {
        int local = tile % Constants.ChunkSize;
        return local < 0 ? local + Constants.ChunkSize : local;
    }
}
