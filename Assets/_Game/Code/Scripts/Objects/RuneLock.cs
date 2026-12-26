using UnityEngine;
using YNQ.InteractionSystem;

namespace YNQ
{
    public class RuneLock : ALock
    {
        [SerializeField] private Animator lockAnimator;
        
        public override InteractionType Type => InteractionType.Short;

        public override InteractionTag Tag => InteractionTag.Default;

        public override void ToggleLock(bool open)
        {
            if(open)
            {
                lockAnimator.SetTrigger("Play");
            }
        }

        public override void InteractionUpdate(InteractionContext context) { }

        public override void EndInteraction() { }

        protected override void OnKeyMatch(InteractionContext context) 
        {
            ToggleLock(true);
        }
    }
}
