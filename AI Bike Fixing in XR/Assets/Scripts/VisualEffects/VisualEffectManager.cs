using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[System.Serializable]
public class VisualEffectMapping
{
    public string actionName;              // Name of the action for clarity
    public KeyCode key;                    // The key that triggers this effect
    public GameObject targetObject;        // The object the effect is applied to
    public Material newMaterial;           // Optional: Material to apply
    public bool addOutline;                // Enable outline effect
    public Color outlineColor = Color.white; // Outline color
    [Range(0f, 10f)]
    public float outlineWidth = 2f;        // Outline width
    public Outline.Mode outlineMode = Outline.Mode.OutlineAll; // Outline mode
    public ParticleSystem particleEffect;  // Optional: Particle system for visual flair
    public bool toggleVisibility;          // Toggle visibility of the object

#if UNITY_EDITOR
    [Tooltip("Drag a script here to attach dynamically.")]
    public MonoScript scriptToAttach;      // MonoScript reference for attaching a script
#endif
}

public class VisualEffectManager : MonoBehaviour
{
    public VisualEffectMapping[] visualEffects; // Array of visual effects mappings
    private Dictionary<GameObject, Material> originalMaterials = new Dictionary<GameObject, Material>();
    private Dictionary<GameObject, bool> outlineStates = new Dictionary<GameObject, bool>(); // Tracks outline states
    private Dictionary<GameObject, bool> visibilityStates = new Dictionary<GameObject, bool>(); // Tracks visibility states

    void Start()
    {
        // Store original materials of objects and initialize states
        foreach (var effect in visualEffects)
        {
            if (effect.targetObject != null)
            {
                var renderer = effect.targetObject.GetComponent<Renderer>();
                if (renderer != null && !originalMaterials.ContainsKey(effect.targetObject))
                {
                    originalMaterials.Add(effect.targetObject, renderer.material);
                }

                // Initialize states as off
                outlineStates[effect.targetObject] = false;
                visibilityStates[effect.targetObject] = effect.targetObject.activeSelf;
            }
        }
    }

    void Update()
    {
        // Listen for key presses and toggle effects
        foreach (var effect in visualEffects)
        {
            if (Input.GetKeyDown(effect.key))
            {
                ToggleEffect(effect);
            }
        }
    }

    void ToggleEffect(VisualEffectMapping effect)
    {
        if (effect.targetObject != null)
        {
            // Toggle visibility
            if (effect.toggleVisibility)
            {
                bool newState = !visibilityStates[effect.targetObject];
                effect.targetObject.SetActive(newState);
                visibilityStates[effect.targetObject] = newState;
                Debug.Log($"{effect.targetObject.name} visibility set to {newState}");
            }

            // Toggle outline effect
            if (outlineStates[effect.targetObject])
            {
                ResetEffect(effect.targetObject);
                outlineStates[effect.targetObject] = false;
            }
            else
            {
                ApplyEffect(effect);
                outlineStates[effect.targetObject] = true;
            }
        }
    }

    void ApplyEffect(VisualEffectMapping effect)
    {
        if (effect.targetObject != null)
        {
            // Apply new material if specified
            if (effect.newMaterial != null)
            {
                var renderer = effect.targetObject.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material = effect.newMaterial;
                }
            }

            // Add or configure outline effect
            if (effect.addOutline)
            {
                var outline = effect.targetObject.GetComponent<Outline>();
                if (outline == null)
                {
                    outline = effect.targetObject.AddComponent<Outline>();
                }

                outline.OutlineColor = effect.outlineColor;
                outline.OutlineWidth = effect.outlineWidth;
                outline.OutlineMode = effect.outlineMode;
                outline.enabled = true;
            }

            // Play particle effect if specified
            if (effect.particleEffect != null)
            {
                ParticleSystem ps = Instantiate(effect.particleEffect, effect.targetObject.transform.position, Quaternion.identity);
                ps.Play();
                Destroy(ps.gameObject, ps.main.duration);
            }

#if UNITY_EDITOR
            // Attach the script if specified
            if (effect.scriptToAttach != null)
            {
                Type scriptType = effect.scriptToAttach.GetClass();
                if (scriptType != null && effect.targetObject.GetComponent(scriptType) == null)
                {
                    effect.targetObject.AddComponent(scriptType);
                    Debug.Log($"Attached script {scriptType.Name} to {effect.targetObject.name}");
                }
            }
#endif
        }
    }

    void ResetEffect(GameObject targetObject)
    {
        if (targetObject != null)
        {
            // Reset material to original
            var renderer = targetObject.GetComponent<Renderer>();
            if (renderer != null && originalMaterials.ContainsKey(targetObject))
            {
                renderer.material = originalMaterials[targetObject];
            }

            // Remove outline effect
            var outline = targetObject.GetComponent<Outline>();
            if (outline != null)
            {
                outline.enabled = false;
            }

            // Remove attached script
#if UNITY_EDITOR
            foreach (var effect in visualEffects)
            {
                if (effect.targetObject == targetObject && effect.scriptToAttach != null)
                {
                    Type scriptType = effect.scriptToAttach.GetClass();
                    if (scriptType != null)
                    {
                        var attachedScript = targetObject.GetComponent(scriptType);
                        if (attachedScript != null)
                        {
                            Destroy(attachedScript);
                            Debug.Log($"Removed script {scriptType.Name} from {targetObject.name}");
                        }
                    }
                }
            }
#endif
        }
    }
}
