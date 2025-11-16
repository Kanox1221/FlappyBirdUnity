using UnityEngine;
using UnityEngine.UI;

public class PipeBottomScript : MonoBehaviour
{
    public Text scoreText;
    private int currentScore;
    public float levelTwoPosOffset = 2;
    private Vector3 origPos;
    private bool hasShifted = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = GameObject.FindGameObjectWithTag("Score").GetComponent<Text>();
        currentScore = int.Parse(scoreText.text);

        origPos = transform.position;
        hasShifted = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!hasShifted && currentScore > 10)
        {
            Vector3 newPos = origPos;
            newPos.y += levelTwoPosOffset;
            transform.position = newPos;
            hasShifted = true;
        }
    }
}
