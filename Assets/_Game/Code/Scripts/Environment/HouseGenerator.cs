using UnityEngine;
using YNQ.Environment;

namespace YNQ
{
    public class HouseGenerator : MonoBehaviour
    {
        [SerializeField] private RoomNode[] roomNodes;

        public void Generate()
        {
            foreach(var node in roomNodes)
            {
                node.CreateNeighborsList();
            }
        }
    }
}
