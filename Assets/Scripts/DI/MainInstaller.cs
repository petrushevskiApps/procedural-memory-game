using PetrushevskiApps.MemoryGame.Scripts.Controllers;
using PetrushevskiApps.MemoryGame.Scripts.Controllers.CardMatch;
using PetrushevskiApps.MemoryGame.Scripts.Controllers.Moves;
using PetrushevskiApps.MemoryGame.Scripts.Data;
using PetrushevskiApps.MemoryGame.Scripts.Factories;
using PetrushevskiApps.MemoryGame.Scripts.Firebase;
using PetrushevskiApps.MemoryGame.Scripts.UserInterface;
using PetrushevskiApps.MemoryGame.Scripts.Utilities;
using UnityEngine;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.DI
{
    public class MainInstaller : MonoInstaller
    {
    [SerializeField]
    private GameObject _cardViewPrefab;

    [Header("Card Factory Settings")]
    [SerializeField]
    private CardThemeData _cardThemeData;

    public override void InstallBindings()
    {
        Container.BindMemoryPool<CardView, CardView.Pool>()
            .WithInitialSize(10)
            .FromComponentInNewPrefab(_cardViewPrefab)
            .UnderTransformGroup("CardViewsPool");

        BindCardDataFactory();

        Container
            .BindInterfacesTo<LevelController>()
            .AsSingle();
        
        Container
            .Bind<IScreensManager>()
            .To<ScreensManager>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container
            .Bind<IDifficultyController>()
            .To<DifficultyController>()
            .AsSingle();
        
        Container
            .Bind<IPlayerNameController>()
            .To<PlayerNameController>()
            .AsSingle();
        
        Container
            .Bind<IHighscoreController>()
            .To<HighscoreController>()
            .AsSingle();
        
        Container
            .Bind<ITimerController>()
            .To<TimerController>()
            .AsSingle();
        
        Container
            .Bind<IFirebaseService>()
            .To<FirebaseService>()
            .AsSingle(); 
        
        Container
            .Bind<ICardMatchHandler>()
            .To<CardMatchHandler>()
            .AsSingle(); 
        
        Container
            .Bind<IMovesTracker>()
            .To<MovesTracker>()
            .AsSingle(); 
        
        Container
            .Bind<IScoreCalculator>()
            .To<ScoreCalculator>()
            .AsSingle(); 
        Container
            .Bind<IGridController>()
            .To<GridController>()
            .AsSingle(); 
        Container
            .Bind<IGridView>()
            .To<GridView>()
            .FromComponentInHierarchy()
            .AsSingle(); 
    }

    private void BindCardDataFactory()
    {
        if (_cardThemeData != null)
        {
            Container
                .Bind<ICardDataFactory>()
                .FromMethod(context => new PhotoCardDataFactory(_cardThemeData))
                .AsSingle();
        }
        else
        {
            Container
                .Bind<ICardDataFactory>()
                .To<ColorCardDataFactory>()
                .AsSingle();
        }
    }
    }
}