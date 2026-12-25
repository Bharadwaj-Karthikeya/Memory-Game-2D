using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Card : MonoBehaviour
{
    public int cardID;
    private Button button;

    public GameObject cardClosedImage;
    public Image cardOpenedImage;
    public GameManager GameManager;

    public bool isMatched = false;

    void Awake()
    {
        button = GetComponent<Button>();
    }

    public void SetupCard(Sprite emoji, int id, GameManager manager)
    {
        cardOpenedImage.sprite = emoji;
        cardID = id;
        GameManager = manager;
        FlipDownAnimated();
    }


    public void OnCardClicked()
    {
        if (!isMatched && cardOpenedImage != null && !cardOpenedImage.gameObject.activeSelf)
        {
            FlipUpAnimated();
            GameManager.OnCardFlipped(this);
        }
    }


    public void FlipUpAnimated()
    {
        if (!gameObject.activeInHierarchy) return;
        StartCoroutine(FlipCard(true)); 
    }

    public void FlipDownAnimated()
    {
        if (!gameObject.activeInHierarchy) return;
        StartCoroutine(FlipCard(false)); 
    }


    public void SetInteractable(bool interactable)
    {
        if (button != null)
        {
            button.interactable = interactable;
        }
    }

    IEnumerator FlipCard(bool faceUp)
    {
        float flipDuration = 0.2f;
        float elapsedTime = 0f;
        Vector3 startScale = transform.localScale;
        Vector3 midScale = new Vector3(0f, 1f, 1f);

        while (elapsedTime < flipDuration)
        {
            transform.localScale = Vector3.Lerp(startScale, midScale, elapsedTime / flipDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.localScale = midScale;

        cardOpenedImage.gameObject.SetActive(faceUp);
        cardClosedImage.gameObject.SetActive(!faceUp);

        elapsedTime = 0f;
        while (elapsedTime < flipDuration)
        {
            transform.localScale = Vector3.Lerp(midScale, startScale, elapsedTime / flipDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.localScale = startScale;
    }


    public void SetMatched()
    {
        isMatched = true;
        SetInteractable(false); 
    }



}
