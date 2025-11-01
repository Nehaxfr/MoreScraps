using System.Collections;
using UnityEngine;

namespace MoreScraps.Behaviors
{
    public class Ricard : PhysicsProp
    {
        public Ricard()
        {
            customGrabTooltip = "Maitre Marc n'est pas loins... [E]";
        }

        public override void Start()
        {
            base.Start();
        }

        public override void Update()
        {
            base.Update();
        }

        public override void ItemActivate(bool used, bool buttonDown = true)
        {
            base.ItemActivate(used, buttonDown);

            if (playerHeldBy != null && base.IsOwner)
            {
                playerHeldBy.activatingItem = buttonDown;
                playerHeldBy.playerBodyAnimator.SetBool("useTZPItem", buttonDown);
            }
            StartCoroutine(undoAnimation());


        }

        public IEnumerator undoAnimation()
        {
            yield return new WaitForSeconds(3);
            if (base.IsOwner)
            {
                playerHeldBy.playerBodyAnimator.SetBool("useTZPItem", false);
                playerHeldBy.activatingItem = false;

            }
        }
    }
}