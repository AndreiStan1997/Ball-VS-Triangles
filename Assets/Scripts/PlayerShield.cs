using UnityEngine;
using System.Collections;

public class PlayerShield : MonoBehaviour
{
    public bool isActive = false;
    public float duration = 5f;

    public GameObject shieldVisual; // opțional

    public void ActivateShield(float time)
    {
        StopAllCoroutines();
        StartCoroutine(ShieldRoutine(time));
    }

    IEnumerator ShieldRoutine(float time)
    {
        isActive = true;

        if (shieldVisual != null)
            shieldVisual.SetActive(true);

        yield return new WaitForSeconds(time);

        isActive = false;

        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }
}