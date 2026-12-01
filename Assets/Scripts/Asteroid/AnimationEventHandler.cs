using UnityEngine;

public class AnimationEventHandler : MonoBehaviour
{
    private Asteroid _asteroid;

    private void Awake()
    {
        _asteroid = GetComponentInParent<Asteroid>();
    }

    public void OnExplodeAnimationEnd()
    {
        _asteroid.OnExplodeAnimationEnd();
    }
}
