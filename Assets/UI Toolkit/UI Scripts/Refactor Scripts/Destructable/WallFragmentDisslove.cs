using System.Collections;
using UnityEngine;

public class WallFragmentDisslove : MonoBehaviour
{
    float dissolveSpeed = 1f; // Adjust this value to control the speed of the dissolve effect

    private SpriteRenderer[] wallFragments;

    private void Start()
    {
        wallFragments = GetComponentsInChildren<SpriteRenderer>();

        StartCoroutine(DissolveFragments());
    }

    private IEnumerator DissolveFragments()
    {
        foreach (SpriteRenderer fragment in wallFragments)
        {
            // Skip fragments that have already been destroyed.
            if (fragment == null)
                continue;

            Material fragmentMaterial = fragment.material;

            if (fragmentMaterial == null)
                continue;

            if (!fragmentMaterial.HasProperty("_DissolveAmount"))
                continue;

            while (fragment != null &&
                   fragmentMaterial != null &&
                   fragmentMaterial.GetFloat("_DissolveAmount") < 1f)
            {
                float newDissolveAmount =
                    fragmentMaterial.GetFloat("_DissolveAmount")
                    + dissolveSpeed * Time.deltaTime;

                fragmentMaterial.SetFloat(
                    "_DissolveAmount",
                    Mathf.Clamp01(newDissolveAmount)
                );

                yield return null;
            }
        }
        // After all fragments have dissolved, destroy the parent object
        Destroy(gameObject);
    }
}
