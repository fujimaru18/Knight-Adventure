using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreTextMesh;


    private void Update()
    {
        ScoreUpdate();
    }

    private string ScoreUpdate()
    {

        return scoreTextMesh.text = "SCORE: " + GameManager.Instance.GetScore().ToString();
    }
}
