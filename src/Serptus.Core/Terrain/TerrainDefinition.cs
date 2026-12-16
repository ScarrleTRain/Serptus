using System;
using System.Collections.Generic;
using System.Text;

namespace Serptus.Core.Terrain
{
    internal class TerrainDefinition
    {
        // Core
        public required string Name { get; set; }
        public required bool IsWalkable { get; set; }
        public required bool IsTransparent { get; set; }
        public required TerrainType Type { get; set; }

        // Properties
        public bool IsDescent { get; set; } = false;
        public bool DoesBlockProjectiles { get; set; } = true;
        public bool IsFlammable { get; set; } = false;
        public bool IsSafePlayerSpawn { get; set; } = true;
        public bool IsSafeMobSpawn { get; set; } = true;
        public int BaseDurability { get; set; } = 0; // Immediately destructable?
        public TerrainDefinition? OnDestructionBecome { get; set; } // Null is indestructable
        public int MovementCost { get; set; } = 1;
        public int DamageOnEntry { get; set; } = 0;
        public int DamagePerTurn { get; set; } = 0;
        public int LightEmission { get; set; } = 0;
        public int NoiseEmission { get; set; } = 0;
    }
}
