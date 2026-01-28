using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public struct CardViewData
    {
    public int Id { get; }
    public Sprite CardFace { get; }
    public Color CardColorFace { get; }

    public CardViewData(int id, Sprite cardFace)
    {
        Id = id;
        CardFace = cardFace;
        CardColorFace = Color.white;
    }

    public CardViewData(int id, Color color)
    {
        Id = id;
        CardColorFace = color;
        CardFace = null;
    }
    }
}