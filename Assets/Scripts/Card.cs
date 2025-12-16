using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Card : MonoBehaviour, IPointerClickHandler
{
    public int cardID;
    public bool flipped { set; get; }
    Image cardImage;
    private Animator anim;
     
    private void Start()
    {
        anim = GetComponent<Animator>();
        cardImage = GetComponent<Image>();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (flipped|| CardManager.instance.numberOfFlippedCard>1 || !CardManager.instance.revealed ) return;
		flipped = true;
        Sfx.instance.Flip();
		StartCoroutine(FlipCard());
    }

    IEnumerator FlipCard()
    {
		anim.Play("Flip Aniamtion");
        yield return new WaitForSeconds(0.3f);
		CardManager.instance.ShowCard(cardImage);
	}
        
}
