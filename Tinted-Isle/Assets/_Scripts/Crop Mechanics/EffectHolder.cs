using System.Collections.Generic;
using UnityEngine;

public class EffectHolder : MonoBehaviour
{
    private Plot _plot;

    public EffectComponent[] GetEffectComponents() => GetComponents<EffectComponent>();
    
    public void AddCopiedStatus(EffectComponent effectToCopy)
    {
        if (IsEffectPresent(effectToCopy, out EffectComponent effectAlreadyAttached))
        {
            effectAlreadyAttached.AddStack(effectToCopy.StackCount);
            return;
        }
        gameObject.AddComponent<EffectComponent>().CopyTo(effectToCopy);
    }

    public void AddEffect(EffectDefinition definition, EffectGiver originGiver)
    {
        if (IsEffectPresent(definition, out EffectComponent effectAlreadyAttached))
        {
            effectAlreadyAttached.AddStack();
            return;
        }
        gameObject.AddComponent<EffectComponent>().Initialize(definition, _plot, originGiver);
    }

    private protected bool IsEffectPresent(EffectDefinition definition, out EffectComponent effectAlreadyAttached)
    {
        EffectComponent[] allCurrentlyAttachedEffects = GetEffectComponents();

        for (int i = 0; i < allCurrentlyAttachedEffects.Length; i++)
        {
            EffectComponent attachedEffect = allCurrentlyAttachedEffects[i];
            if (attachedEffect.Effect.IsEqual(definition.Action.ID))
            {
                effectAlreadyAttached = attachedEffect;
                return true;
            }
        }
        effectAlreadyAttached = null;
        return false;
    }

    private protected bool IsEffectPresent(EffectComponent component, out EffectComponent effectAlreadyAttached)
    {
        EffectComponent[] allCurrentlyAttachedEffects = GetEffectComponents();

        for (int i = 0; i < allCurrentlyAttachedEffects.Length; i++)
        {
            EffectComponent attachedEffect = allCurrentlyAttachedEffects[i];
            if (attachedEffect.Effect.IsEqual(component.Effect))
            {
                effectAlreadyAttached = attachedEffect;
                return true;
            }
        }
        effectAlreadyAttached = null;
        return false;
    }

    private void Awake()
    {
        _plot = GetComponentInParent<Plot>();
    }
}
