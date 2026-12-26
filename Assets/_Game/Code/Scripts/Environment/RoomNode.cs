using System.Collections.Generic;
using UnityEngine;

namespace YNQ
{
    public class RoomNode : MonoBehaviour
    {
        [SerializeField] private RoomNode[] defaultNeighbors;

        private readonly HashSet<RoomNode> _neighbors = new();

        public void CreateNeighborsList()
        {
            _neighbors.Clear();

            foreach(var n in defaultNeighbors)
            {
                Connect(n);
            }
        }

        public void Connect(RoomNode otherRoom)
        {
            _neighbors.Add(otherRoom);
            otherRoom._neighbors.Add(this);
        }

        public void Remove(RoomNode otherRoom)
        {
            _neighbors.Remove(otherRoom);
            otherRoom._neighbors.Remove(this);
        }
    }
}
