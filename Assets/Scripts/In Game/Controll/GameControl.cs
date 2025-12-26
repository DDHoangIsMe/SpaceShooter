using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SpaceShooter.Data;
using SpaceShooter.Model;
using UnityEngine;
using UnityEngine.U2D;

public enum StateEndGame
{
    Win,
    Loose,
    Out
}

public class GameControl : SceneSingleton<GameControl>
{
    public bool IsWin = false;
    public SpriteAtlas AtlasBlock;

    [SerializeField]
    private TrashControl _trashCtrl;
    [SerializeField]
    private PopupScoreControl _scorePopup;
    [SerializeField]
    private RecordTableControl _recordTable;
    [SerializeField]
    private PopupGameControl _popupCtrl;
    [SerializeField]
    private InteractBoard _interactB;
    
    private bool _isEnd = false;
    private List<ModelBlocks> _shapeBlocks;
    public List<ModelBlocks> ShapeBlocks
    {
        get
        {
            if (_shapeBlocks == null)
            {
                _shapeBlocks = LoadData.LoadAllTypeFromResources<ModelBlocks>(ValueData.RESOURCE_PATH_JSON + ValueData.BLOCK_SHAPE_PATH).ToList();
            }
            return _shapeBlocks;
        }
    }

    public Sprite GetSpriteBlock(string nameBlock)
    {
        return AtlasBlock.GetSprite(nameBlock);
    }

    public void ColliderEnter(StateTrash state)
    {
        //Todo: Animation clear block
        _trashCtrl.ShowAction(state);

        if (state == StateTrash.Trash)
        {
            _recordTable.UseStep();
        }
    }

    public void ScoreAction(int number)
    {
        //Visual
        int score = _scorePopup.OnGainScore(number);
        //Logic
        _recordTable.OnGainScore(score);
    }

    public void RecordType(int type)
    {
        _recordTable.ScoreBlock(type);
    }

    public void EndGame(StateEndGame state = StateEndGame.Out)
    {
        if (_isEnd)
        {
            return;
        }

        switch (state)
        {
            case StateEndGame.Loose:
                _popupCtrl.ShowRetryPopup();
                break;
            case StateEndGame.Win:
                _isEnd = true;
                _popupCtrl.ShowResultPopup();
                _interactB.EndGameEvent();
                break;
            case StateEndGame.Out:
                _isEnd = true;
                _popupCtrl.ShowResultPopup();
                _interactB.EndGameEvent();
                break;
        }
    }

    public int GetScore()
    {
        return _recordTable.Score;
    }

    public int GetCompletedTargets()
    {
        return _recordTable.CompletedTarget;
    }

    public void GetMoreChance()
    {
        _recordTable.AddStep(5);
    }
}
