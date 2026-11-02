using UnityEngine;
using UnityEngine.UI;

public class PlayerTokens : MonoBehaviour
{
    [SerializeField] private Text TokenText;
    private int tokenCount = 0;
    public static PlayerTokens Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateTokenCount(10);
    }

    public void UpdateTokenCount(int delta)
    {
        tokenCount += delta;
        UpdateTokenText();
    }

    private void UpdateTokenText()
    {
        TokenText.text = tokenCount.ToString();
    }
}
