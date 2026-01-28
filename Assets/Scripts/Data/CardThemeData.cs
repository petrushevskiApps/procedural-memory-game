using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.Data
{
    [CreateAssetMenu(
        fileName = "CardThemeData", 
        menuName = "Card Game/Card Theme Data", 
        order = 1)]
    public class CardThemeData : ScriptableObject
    {
        [SerializeField]
        private Sprite[] _cardFaceSprites;

        public int TotalTextures
        {
            get
            {
                if (_cardFaceSprites != null)
                {
                    return _cardFaceSprites.Length;
                }
                return 0;
            }
        }

        public Sprite GetSpriteAt(int index)
        {
            if (_cardFaceSprites != null && index >= 0 && index < _cardFaceSprites.Length)
            {
                return _cardFaceSprites[index];
            }
            return null;
        }
    }
}
