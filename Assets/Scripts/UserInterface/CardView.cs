using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using PrimeTween;
using Random = UnityEngine.Random;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    [RequireComponent(typeof(Button))]
    public class CardView : MonoBehaviour
    {
    public event Action<CardView> CardClickedEvent;
    
    [SerializeField]
    private GameObject _cardBack;
    [SerializeField]
    private Image _cardFace;
    [SerializeField]
    private float _flipDuration = 0.5f;
    [SerializeField]
    private Ease _flipEase = Ease.OutBack;

    private Button _cardButton;
    private bool _isBlocked;

    public int MatchId { get; private set; }

    private void Awake()
    {
        _cardButton = GetComponent<Button>();
    }

    private void InitializeCardRotations()
    {
        _cardBack.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
        _cardFace.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
    }

    private void OnEnable()
    {
        _cardButton.onClick.AddListener(CardClicked);
    }

    private void OnDisable()
    {
        _cardButton.onClick.RemoveListener(CardClicked);
    }

    private void CardClicked()
    {
        if (_isBlocked)
        {
            return;
        }
        FlipCard(false);
        CardClickedEvent?.Invoke(this);
    }

    private void Setup(CardViewData cardViewData)
    {
        InitializeCardRotations();
        MatchId = cardViewData.Id;
        SetCardFace(cardViewData.CardFace);
        SetCardFaceColor(cardViewData.CardColorFace);
    }

    private void SetCardFace(Sprite cardFace)
    {
        if (_cardFace != null && cardFace != null)
        {
            _cardFace.sprite = cardFace;
        }
    }

    private void SetCardFaceColor(Color color)
    {
        if (_cardFace != null)
        {
            _cardFace.color = color;
        }
    }

    private void FlipCard(bool isHidden)
    {
        _cardButton.interactable = false;

        Vector3 cardBackStartAngle = _cardBack.transform.localEulerAngles;
        Vector3 cardFaceStartAngle = _cardFace.transform.localEulerAngles;

        float halfDuration = _flipDuration / 2f;

        if (isHidden)
        {
            Tween.LocalEulerAngles(
                _cardFace.transform,
                cardFaceStartAngle,
                new Vector3(0f, 90f, 0f),
                halfDuration,
                _flipEase
            ).OnComplete(() =>
            {
                Tween.LocalEulerAngles(
                    _cardBack.transform,
                    new Vector3(0f, 90f, 0f),
                    new Vector3(0f, 0f, 0f),
                    halfDuration,
                    _flipEase
                ).OnComplete(() =>
                {
                    _cardButton.interactable = true;
                });
            });
        }
        else
        {
            Tween.LocalEulerAngles(
                _cardBack.transform,
                cardBackStartAngle,
                new Vector3(0f, 90f, 0f),
                halfDuration,
                _flipEase
            ).OnComplete(() =>
            {
                Tween.LocalEulerAngles(
                    _cardFace.transform,
                    new Vector3(0f, 90f, 0f),
                    new Vector3(0f, 0f, 0f),
                    halfDuration,
                    _flipEase
                ).OnComplete(() =>
                {
                    _cardButton.interactable = false;
                });
            });
        }
    }

    public void Reveal()
    {
        FlipCard(false);
    }

    public void Reset()
    {
        FlipCard(true);
    }

    public void SetBlocked(bool isBlocked)
    {
        _isBlocked = isBlocked;
    }
    public class Pool : MonoMemoryPool<CardViewData, CardView>
    {
        protected override void Reinitialize(CardViewData effectData, CardView view)
        {
            view.Setup(effectData);
        }
    }
    }
}