using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Match3
{
    public class M3ColorPiece : MonoBehaviour
    {
        [SerializeField] private M3ColorSprite[] colorSpritesArray;
        [SerializeField]private SpriteRenderer sprite;
        
        public M3ColorType Color { get; private set; }
        private Dictionary<M3ColorType, Sprite> _colorSpriteDict = new();

        public void SetColor(M3ColorType newColor)
        {
            Color = newColor;
            
            if (_colorSpriteDict == null || _colorSpriteDict.Count == 0)
            {
                _colorSpriteDict = colorSpritesArray.ToDictionary(a => a.color, a => a.sprite);
            }
            
            if (_colorSpriteDict.ContainsKey(newColor))
            {
                sprite.sprite = _colorSpriteDict[newColor];
            }
        }
    }
}