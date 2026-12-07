using UnityEngine;
using DG.Tweening;

public class Card : MonoBehaviour
{
    public void FlipCard()
    {
        Vector3 cardRotation = transform.localEulerAngles;
        cardRotation.y += 180f;
        transform.DORotate(cardRotation, 0.5f);
    }
}
