using UnityEngine;

public class ColorHandler : MonoBehaviour
{
    private Renderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
    }

    public void ChangeToRandomColor()
    {
        if (_renderer != null)
        {
            _renderer.material.color = Random.ColorHSV();
        }
    }
}