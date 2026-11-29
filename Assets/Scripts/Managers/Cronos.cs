using UnityEngine;

public class Cronos : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float timeScale;

    [ContextMenu("SlowMo")]
    private void SlowMo()
    {
        Time.timeScale = timeScale;
    }
}
