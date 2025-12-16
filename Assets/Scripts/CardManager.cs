using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class CardManager : MonoBehaviour
{  
    public int levelNumber;
    private int matchesToWin = 0;
    public static CardManager instance;
    private List<Image> cards = new List<Image>();
    private List<Sprite> cardsSprite = new List<Sprite>();
    private Image card1;
    private Image card2;
    public int numberOfFlippedCard { set; get; }
    public int matches { set; get; }
    public int turns { set; get; }
    public bool revealed { set; get; }
    [SerializeField] private Sprite cardBackSprite;
    [SerializeField] Image cardPrefab;
    [SerializeField] private GameObject cardsPanel;
    [SerializeField] Transform canvas;
    [SerializeField] float revealTime;
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        GetCards();
    }
    public void LoadNextLevel()
    {
        StopAllCoroutines();
        numberOfFlippedCard = 0;
        levelNumber++;
        matches = 0;
        turns = 0;
        card1 = null;
        card2 = null;
        revealed = false;
        UIManager.instance.UpdateTexts(matches, turns);
        GetCards();
    }
    private void GetCards()
    {
        string path = $"Levels/Level_{levelNumber}";
        CardLevel level = Resources.Load<CardLevel>(path);
        if (level == null) return;
        var pool = new List<Sprite>(level.sprites.Count * 2);
        matchesToWin = level.sprites.Count;
        foreach (var s in level.sprites)
        {
            if (s == null) continue;
            pool.Add(s);
            pool.Add(s);
        }
        foreach (var img in cards)
        {
            if (img != null) Destroy(img.gameObject);
        }
        cards.Clear();
        cardsSprite.Clear();
        var idBySprite = new Dictionary<Sprite, int>();
        int nextId = 0;
        foreach (var sp in pool)
        {
            var img = Instantiate(cardPrefab, canvas);
            var cardComp = img.GetComponent<Card>();
            if (cardComp == null) cardComp = img.gameObject.AddComponent<Card>();
            if (!idBySprite.TryGetValue(sp, out int id))
            {
                id = nextId++;
                idBySprite[sp] = id;
            }
            cardComp.cardID = id;
            cardComp.flipped = false;
            img.sprite = sp;
            cards.Add(img);
        }
        ShffleCards();
        Invoke(nameof(HideCard), revealTime);
    }
    private void HideCard()
    {
        cardsSprite = new List<Sprite>(new Sprite[cards.Count]);
        for (int i = 0; i < cards.Count; i++)
        {
            cardsSprite[i] = cards[i].sprite;
            cards[i].sprite = cardBackSprite;
        }
        revealed = true;
    }
    private void ShffleCards()
    {
        System.Random rng = new System.Random();
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            var temp = cards[i];
            cards[i] = cards[j];
            cards[j] = temp;
        }
        for (int i = 0; i < cards.Count; i++)
        {
            cards[i].transform.SetParent (cardsPanel.transform);
        }
    }
    private void HideSingleCard(Image card)
    {
        card.sprite = cardBackSprite;
    }
    public void ShowCard(Image cardImage)
    {
        
        numberOfFlippedCard++;
        if (numberOfFlippedCard == 1) card1 = cardImage;
        if (numberOfFlippedCard == 2) card2 = cardImage;
        int index = cards.IndexOf(cardImage);
        cardImage.sprite = cardsSprite[index];
        if (numberOfFlippedCard == 2)
        {
            StartCoroutine( ChecKMatching());
        }
    }
    private IEnumerator ChecKMatching()
    {
        bool match = card1.GetComponent<Card>().cardID == card2.GetComponent<Card>().cardID;
        if (!match)
        {
            turns++;
            Sfx.instance.Mismatch();
        }
        else
        {
            Sfx.instance.Match();
            matches++;
            if(matches>=matchesToWin)
            {
                UIManager.instance.NextLevel();   
            }
        }
        UIManager.instance.UpdateTexts(matches, turns);
        yield return new WaitForSeconds(1);
        if (!match)
        {
            card1.GetComponent<Card>().flipped = false;
            card2.GetComponent<Card>().flipped = false;
            card1.sprite = cardBackSprite;
            card2.sprite = cardBackSprite;
            card1.GetComponent<Animator>().Play("Idle");
			card2.GetComponent<Animator>().Play("Idle");
		}
        numberOfFlippedCard = 0;
    }
}
