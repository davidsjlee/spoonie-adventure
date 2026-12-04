using UnityEngine;

public class PointCounter : MonoBehaviour
{
    [SerializeField] TextMesh label;

    int count;

    public int Count => count;

    void Awake()
    {
        ShowCount();
    }

    public void AddCatch()
    {
        count++;
        ShowCount();
    }

    void ShowCount()
    {
        if (label != null)
            label.text = count.ToString();
    }
}
