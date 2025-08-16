using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Rendering.PostProcessing.PostProcessResources;

public class DamageFlash : MonoBehaviour
{
    [Header("Place this script in the SkinnedMeshRenderer GameObject")]
    public Material flashShader;
    public float flashTime = 0.1f;
    public Color flashColor = Color.red;

    private Material originalMaterial;
    private Material uniqueFlashMaterial;
    private SkinnedMeshRenderer skinnedMeshRenderer;
    private Coroutine flashCoroutine;

    // Start is called before the first frame update
    void Start()
    {
        Store();
    }

    // Update is called once per frame
    void Update()
    {


    }

    private void Store()
    {
        Renderer renderer = GetComponent<Renderer>();
        uniqueFlashMaterial = flashShader;
        Texture tex = renderer.material.GetTexture("_BaseMap");
        uniqueFlashMaterial.SetTexture("_BaseMap", tex);
        skinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
        originalMaterial = skinnedMeshRenderer.material;
    }

    public void ExecuteFlash()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        flashCoroutine = StartCoroutine(Flash());
    }
    private IEnumerator Flash()
    {
        uniqueFlashMaterial.SetColor("_FlashColor", flashColor);
        skinnedMeshRenderer.material = uniqueFlashMaterial;
        yield return new WaitForSeconds(flashTime);

        skinnedMeshRenderer.material = originalMaterial;

    }
}
