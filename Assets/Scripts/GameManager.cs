using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("References")]
    public GameObject cardPrefab;
    public Transform cardGrid;
    public Sprite[] allEmojiSprites;
    public GridLayoutGroup cardGridCount;

    [Header("Game Settings")]
    public int numberOfPairs = 6;

    private List<Card> spawnedCards = new List<Card>();
    private Card firstFlippedCard = null;
    private Card secondFlippedCard = null;
    private bool isProcessing = false;
    private int matchedPairs = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UIManager.instance.ShowStartPanel();
    }

    public void StartGameWithDifficulty(int pairCount)
    {
        numberOfPairs = pairCount;
        UIManager.instance.ShowGameplayPanel();
        AdjustGridColumns();
        StartCoroutine(GenerateBoardWithOptionalPreview());
    }

    IEnumerator GenerateBoardWithOptionalPreview()
    {
        PrepareBoard();
        yield return new WaitForEndOfFrame(); 

        float previewTime = 0f;
        if (numberOfPairs > 3 && numberOfPairs <= 6) previewTime = 2f;
        else if (numberOfPairs > 6) previewTime = 3f;

        if (previewTime > 0f)
        {
            foreach (Card c in spawnedCards)
            {
                c.FlipUpAnimated();
                c.SetInteractable(false);
            }

            yield return new WaitForSeconds(previewTime);

            foreach (Card c in spawnedCards)
            {
                if (!c.isMatched)
                {
                    c.FlipDownAnimated();
                    c.SetInteractable(true);
                }
            }
        }
        else
        {
            foreach (Card c in spawnedCards)
                c.SetInteractable(true);
        }

        yield return new WaitForSeconds(0.5f);
    }

    void PrepareBoard()
    {
        List<Sprite> chosenEmojis = new List<Sprite>();
        HashSet<int> usedIndices = new HashSet<int>();

        while (chosenEmojis.Count < numberOfPairs)
        {
            int index = Random.Range(0, allEmojiSprites.Length);
            if (usedIndices.Add(index))
                chosenEmojis.Add(allEmojiSprites[index]);
        }

        List<CardData> deck = new List<CardData>();
        for (int i = 0; i < numberOfPairs; i++)
        {
            Sprite emoji = chosenEmojis[i];
            deck.Add(new CardData { sprite = emoji, id = i });
            deck.Add(new CardData { sprite = emoji, id = i });
        }

        ShuffleDeck(deck);
        SpawnCards(deck);
    }

    void SpawnCards(List<CardData> deck)
    {
        foreach (var data in deck)
        {
            GameObject newCardObj = Instantiate(cardPrefab, cardGrid);
            Card card = newCardObj.GetComponent<Card>();
            card.SetupCard(data.sprite, data.id, this);
            spawnedCards.Add(card);
        }
    }

    void ShuffleDeck(List<CardData> deck)
    {
        for (int i = 0; i < deck.Count; i++)
        {
            int rand = Random.Range(i, deck.Count);
            var temp = deck[i];
            deck[i] = deck[rand];
            deck[rand] = temp;
        }
    }

    void AdjustGridColumns()
    {
        int totalCards = numberOfPairs * 2;
        int columns = Mathf.CeilToInt(Mathf.Sqrt(totalCards));
        cardGridCount.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        cardGridCount.constraintCount = columns;
    }

    void DestroyAllCards()
    {
        foreach (Card card in spawnedCards)
        {
            if (card != null) Destroy(card.gameObject);
        }
        spawnedCards.Clear();
    }

    void ResetMatchState()
    {
        firstFlippedCard = null;
        secondFlippedCard = null;
        matchedPairs = 0;
        isProcessing = false;
    }

    public void OnCardFlipped(Card card)
    {
        if (isProcessing) return;

        if (firstFlippedCard == null)
        {
            firstFlippedCard = card;
        }
        else if (secondFlippedCard == null && card != firstFlippedCard)
        {
            secondFlippedCard = card;
            isProcessing = true;
            StartCoroutine(CheckMatch());
        }
    }

    IEnumerator CheckMatch()
    {
        foreach (Card c in spawnedCards)
            c.SetInteractable(false);

        yield return new WaitForSeconds(0.5f);

        if (firstFlippedCard.cardID == secondFlippedCard.cardID)
        {
            firstFlippedCard.SetMatched();
            secondFlippedCard.SetMatched();
            matchedPairs++;

            if (matchedPairs == numberOfPairs)
            {
                yield return new WaitForSeconds(0.5f);
                StartCoroutine(HandleGameWin());
                yield break;
            }
        }
        else
        {
            firstFlippedCard.FlipDownAnimated();
            secondFlippedCard.FlipDownAnimated();
        }

        firstFlippedCard = null;
        secondFlippedCard = null;
        isProcessing = false;

        foreach (Card c in spawnedCards)
        {
            if (!c.isMatched)
                c.SetInteractable(true);
        }
    }

    IEnumerator HandleGameWin()
    {
        foreach (Card card in spawnedCards)
        {
            Destroy(card.gameObject);
            yield return new WaitForSeconds(0.05f);
        }

        spawnedCards.Clear();
        yield return new WaitForSeconds(0.3f);
        ResetMatchState();
        UIManager.instance.ShowFinishPanel();
    }

    public void RestartGame()
    {
        StopAllCoroutines();

        bool fromFinishPanel = UIManager.instance.IsFinishPanelActive();

        if (fromFinishPanel)
        {
            ResetMatchState();
            UIManager.instance.ShowGameplayPanel();
            AdjustGridColumns();
            StartCoroutine(GenerateBoardWithOptionalPreview());
        }
        else
        {
            StartCoroutine(RestartAfterCleanup());
        }
    }

    IEnumerator RestartAfterCleanup()
    {
        DestroyAllCards();
        ResetMatchState();
        yield return new WaitForEndOfFrame();
        StartCoroutine(GenerateBoardWithOptionalPreview());
    }

    public void ReturnToMenu()
    {
        StopAllCoroutines();
        DestroyAllCards();
        ResetMatchState();
        UIManager.instance.ShowDifficultyPanel();
    }

    class CardData
    {
        public Sprite sprite;
        public int id;
    }
}
