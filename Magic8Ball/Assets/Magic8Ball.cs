using UnityEngine;
using TMPro;
using System.Collections;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private string[] answers = { "Yes", 
        "No", 
        "Ask again later", 
        "Why are you asking me", 
        "Outlook good", 
        "Very Doubtful",
        "Go Away",
        "Sure"};
    public TextMeshProUGUI answerText;

    public float shakeDuration;
    public float shakeMagnitude;

    private Vector3 originalPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            int index = Random.Range(0, answers.Length);
            answerText.text = answers[index];

            StopAllCoroutines();
            StartCoroutine(Shake());
        }
    }

    IEnumerator Shake()
    {
        //track how much time passed in shaking
        float elapsed = 0f;

        //keep shaking until time passed
        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;

            //move ball randomly
            transform.position = originalPosition + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;

            yield return null;
        }

        //return ball back to original position after shaking stops
        transform.position = originalPosition;
    }
}
