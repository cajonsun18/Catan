using Catan.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catan.Core.Models
{
    public class ResourceSupply
    {
        private Dictionary<ResourceType, int> resources;

        public ResourceSupply()
        {
            this.resources = new Dictionary<ResourceType, int>
            {
                { ResourceType.Wood, 19},
                { ResourceType.Brick, 19},
                { ResourceType.Wool, 19},
                { ResourceType.Grain, 19},
                { ResourceType.Ore, 19}
            };
        }

        public bool pickResources(ResourceType resource, int amount)
        {
            int resourceAmount = resources[resource];
            int newResourceAmount = resourceAmount - amount;

            if(newResourceAmount >= 0 && amount > 0)
            {
                resources[resource] -= amount;
            }
            else
            {
                return false;
            }

            return true;
        }

        public bool insertResources(ResourceType resource, int amount)
        {
            int resourceAmount = resources[resource];
            int newResourceAmount = resourceAmount + amount;

            if (newResourceAmount < 20 && amount > 0)
            {
                resources[resource] += amount;
            }
            else
            {
                return false;
            }

            return true;
        }

        public int GetCount(ResourceType resource)
        {
            return resources[resource];
        }
    }
}
