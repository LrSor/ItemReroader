using UnityEngine;

public class AnimationEndChecker : MonoBehaviour
{
    public bool IsPlaying { get => _isPlaying; }
    private bool _isPlaying = false;

    public void PlayAnimation() => _isPlaying = true;

    public void EndAnimation() => _isPlaying = false;
}
