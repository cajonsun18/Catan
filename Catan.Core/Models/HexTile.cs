using Catan.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catan.Core.Models
{
    public class HexTile
    {
        public int Q { get; set; }
        public int R { get; set; }
        public TerrainType Terrain { get; set; }
        public int? Number { get; set; }
        public bool HasRobber { get; set; }

        public HexTile(int q, int r, TerrainType terrain, int? number, bool hasRobber)
        {
            Q = q;
            R = r;
            Terrain = terrain;
            Number = number;
            HasRobber = hasRobber;
        }
    }
}
