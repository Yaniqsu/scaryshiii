using System.Collections.Generic;
using UnityEngine;

namespace YNQ
{
    public class RoomNode : MonoBehaviour
    {
        [field: SerializeField] public bool CanBeLocked { get; private set; }
        [SerializeField] private RoomNode[] defaultNeighbors;
        [SerializeField] private ItemNode[] itemNodes;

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
