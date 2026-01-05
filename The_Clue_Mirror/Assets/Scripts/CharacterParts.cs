using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterParts : MonoBehaviour
{
    [SerializeField] public List<SpriteRenderer> bodySpriteRenderers;

    private static readonly string ventLayer = "Vent";
    private static readonly string defaultLayer = "Default";
    public void SetCharacterPartsLayersToVent()
    {
        for (int i = 0; i < bodySpriteRenderers.Count; i++)
        {
            bodySpriteRenderers[i].sortingLayerName = ventLayer;
        }
    }
    public void SetCharacterPartsLayersOutOfVent()
    {
        for (int i = 0; i < bodySpriteRenderers.Count; i++)
        {
            bodySpriteRenderers[i].sortingLayerName = defaultLayer;
        }
    }
}
