using UnityEngine;
using YNQ.Dark.InventorySystem;
using YNQ.InteractionSystem;

namespace YNQ
{
    public abstract class ALock : MonoBehaviour, IInteractable
    {
        [SerializeField] private string lockID;

        public abstract InteractionType Type { get; }

        public abstract InteractionTag Tag { get; }

        public void BeginInteraction(InteractionContext context)
        {
            if (context.Player.TryGetComponent(out InventoryController inventoryController) &&
                inventoryController.ActiveItem.ItemData.ItemID == lockID)
            {
                inventoryController.DestroyItemInHand();

                OnKeyMatch(context);
            }
        }

        public abstract void ToggleLock(bool open);
        public abstract void InteractionUpdate(InteractionContext context);

        public abstract void EndInteraction();

        protected abstract void OnKeyMatch(InteractionContext context);
    }
}
