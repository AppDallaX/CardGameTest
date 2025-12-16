using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Card Match/Level", fileName = "Level_")]
public class CardLevel : ScriptableObject
{
    public List<Sprite> sprites = new List<Sprite>();
}
