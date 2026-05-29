using UnityEngine;
using UnityEngine.InputSystem;

namespace LowPolyGame.Gameplay.Interaction
{
    [DisallowMultipleComponent]
    public sealed class InteractionDetector : MonoBehaviour
    {
        private const string InteractableTag = "Interactable";
        private const int MaxResults = 16;

        [SerializeField] private InputActionReference interactAction;
        [SerializeField, Min(0.1f)] private float interactionRadius = 1.5f;
        [SerializeField] private LayerMask interactionMask = ~0;

        private readonly Collider[] results = new Collider[MaxResults];

        private void OnEnable()
        {
            interactAction?.action?.Enable();
        }

        private void OnDisable()
        {
            interactAction?.action?.Disable();
        }

        private void Update()
        {
            if (interactAction == null || !interactAction.action.WasPressedThisFrame())
            {
                return;
            }

            IInteractable interactable = FindClosestInteractable();
            interactable?.Interact(gameObject);
        }

        private IInteractable FindClosestInteractable()
        {
            int count = Physics.OverlapSphereNonAlloc(transform.position, interactionRadius, results, interactionMask, QueryTriggerInteraction.Collide);
            float closestDistanceSqr = float.PositiveInfinity;
            IInteractable closestInteractable = null;

            for (int i = 0; i < count; i++)
            {
                Collider candidate = results[i];
                if (candidate == null)
                {
                    continue;
                }

                IInteractable interactable = candidate.GetComponentInParent<IInteractable>();
                if (interactable == null || !HasInteractableTag(candidate, interactable))
                {
                    continue;
                }

                float distanceSqr = (candidate.transform.position - transform.position).sqrMagnitude;
                if (distanceSqr >= closestDistanceSqr)
                {
                    continue;
                }

                closestDistanceSqr = distanceSqr;
                closestInteractable = interactable;
            }

            return closestInteractable;
        }

        private static bool HasInteractableTag(Collider candidate, IInteractable interactable)
        {
            if (candidate.CompareTag(InteractableTag))
            {
                return true;
            }

            return interactable is Component component && component.CompareTag(InteractableTag);
        }
    }
}
