using UnityEngine;
using DG.Tweening;

public class Card : MonoBehaviour
{
    public void FlipCard()
    {
        transform.DORotate(new Vector3(0f, 180f, 0f), 0.5f);
    }
}
