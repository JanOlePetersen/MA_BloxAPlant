using blox;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.XR.Interaction.Toolkit;



public class InteractionManager : MonoBehaviour
{
    private List<SelectionActivation> interactions = new List<SelectionActivation>();

    public void DeactivateAll(SelectionActivation active = null)
    {
        foreach (SelectionActivation interaction in interactions) {
            if (interaction.anyOtherActive && interaction != active) interaction.DeactivateAll();
        }
    }

    public void Add(SelectionActivation interaction)
    {
        if (!interactions.Contains(interaction)) interactions.Add(interaction);
    }

    public void Remove(SelectionActivation interaction)
    {
        if (interactions.Contains(interaction)) interactions.Remove(interaction);
    }
}