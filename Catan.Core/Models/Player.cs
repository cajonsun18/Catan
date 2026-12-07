using Catan.Core.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Resources;
using System.Text;
using System.Xml.Linq;

namespace Catan.Core.Models
{
    public class Player
    {
        /*private int id;
        private string name;
        private PlayerColor color;
        private Dictionary<ResourceType, int> resources;
        private int remainingRoads;
        private int remainingSettlements;
        private int remainingCities;

        public int Id { get => id;}
        public string Name { get => name;}
        public PlayerColor Color { get => color;}
        public Dictionary<ResourceType, int> Resources { get => resources; set => resources = value; }
        public int RemainingRoads { get => remainingRoads; set => remainingRoads = value; }
        public int RemainingSettlements { get => remainingSettlements; set => remainingSettlements = value; }
        public int RemainingCities { get => remainingCities; set => remainingCities = value; } */

        public int Id { get; }
        public string Name { get; }
        public PlayerColor Color { get; }
        public Dictionary<ResourceType, int> Resources { get; set; }
        public int RemainingRoads { get; set; }
        public int RemainingSettlements { get; set; }
        public int RemainingCities { get; set; }
        public int VictoryPoints { get; set; }

        public Player(int id, string name, PlayerColor color)
        {
            Id = id;
            Name = name;
            Color = color;
            Resources = new Dictionary<ResourceType, int>
            {
                { ResourceType.Wood, 0},
                { ResourceType.Brick, 0},
                { ResourceType.Wool, 0},
                { ResourceType.Grain, 0},
                { ResourceType.Ore, 0}
            };
            RemainingRoads = 15;
            RemainingSettlements = 5;
            RemainingCities = 4;
            VictoryPoints = 0;
        }

        public override string ToString() => $"{Name} ({Color})";
    }
}
