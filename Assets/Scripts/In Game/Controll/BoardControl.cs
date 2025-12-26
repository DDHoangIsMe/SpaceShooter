using System;
using System.Collections.Generic;
using DG.Tweening;
using SpaceShooter.Model;
using UnityEngine;

public class BoardControl : SceneSingleton<BoardControl>
{
    private const int SIZE_BOARD = 8;
    private const float SIZE_CELL = 0.5f;

    [SerializeField]
    private InteractBoard _interactCtrl;
    [SerializeField]
    private Camera _mainCam;
    [SerializeField]
    private ChangeImgColor _colorCtrl;

    private List<Action> _stepTemplate = new List<Action>();
    private Queue<Action> _steps;
    private Vector2 _orgCellPos;
    private RowCell[] _allCell;
    private List<Cell> _highLightCell = new List<Cell>();
    private Vector2Int? _preHighLightPos;
    private BlockDataParam _checkData;
    private bool _isIdle = true;

#region Initiate
    protected override void Awake()
    {
        base.Awake();
        float offSetPos = SIZE_BOARD * SIZE_CELL / 2;
        _orgCellPos = new Vector2(transform.position.x - offSetPos, transform.position.y - offSetPos);
        
        _allCell = new RowCell[SIZE_BOARD];
        InitBoard();
        InitProcessSequence();
    }

    private void InitBoard()
    {
        for (int i = 0; i < SIZE_BOARD; i++)
        {
            _allCell[i] = PoolManage.Instance.GetObjFromPool(ValueData.RESOURCE_PATH_DEFAULT + ValueData.ROW_CELL_PATH).GetComponent<RowCell>();
            _allCell[i].transform.SetParent(transform);
            _allCell[i].gameObject.SetActive(true);
            _allCell[i].InitRow(SIZE_BOARD);
        }
    }

    private void InitProcessSequence()
    {
        _stepTemplate.Add(ProcessCoverEff);
        _stepTemplate.Add(GetScoreAbleBlock);
    }
#endregion
    
#region Interact with player
    private Vector2Int WorldToGrid(Vector3 worldPos, ModelBlocks form)
    {
        int i = Mathf.FloorToInt((worldPos.x - _orgCellPos.x) / SIZE_CELL - (form.Width - 1) * 0.5f);
        int j = Mathf.FloorToInt((worldPos.y - _orgCellPos.y) / SIZE_CELL - (form.Height - 1) * 0.5f);
        return new Vector2Int(i, j);
    }

    private bool CheckGridFit(Vector2Int start, int width, int height)
    {
        if (start.x < 0 || //Left Check
            start.y < 0 || //Bottom Check
            width + start.x > SIZE_BOARD || //Right Check
            height + start.y > SIZE_BOARD)  //Top Check
        {
            return false;
        }
        return true;
    }

    private bool CheckGridValid(int startX, int startY, ModelBlockForm[] form)
    {
        for (int i = form.Length - 1; i >= 0; i--)
        {
            if (!_allCell[startY++].CheckAllFormEmpty(form[i].Shape, startX))
            {
                return false;
            }
        }
        return true;
    }

    public void UpdateBlockDragging(BlockInteract blocks)
    {
        if (!_isIdle)
        {//break on processing
            return;
        }

        //Check Block inside board
        Vector2 temp = blocks.transform.position;
        Vector2Int start = WorldToGrid(blocks.transform.position, blocks.FormData);
        if (_preHighLightPos != null)
        {
            if (_preHighLightPos == start)
            {
                return; //Skip
            }
        }
        
        _preHighLightPos = start;

        temp -= new Vector2(blocks.FormData.Width - 1, blocks.FormData.Height - 1) * SIZE_CELL / 2;

        if (CheckGridFit(start, blocks.FormData.Width, blocks.FormData.Height))
        {
            if (CheckGridValid(start.x, start.y, blocks.FormData.Format))
            {
                HighLightNewCell(start.x, start.y, blocks.FormData.Format);
                return;
            }
        }
        DisHighLightCell();
    }

    private void HighLightNewCell(int startX, int startY, ModelBlockForm[] form)
    {
        List<Cell> newHighLight = new List<Cell>();
        for (int i = form.Length - 1; i >= 0; i--)
        {
            newHighLight.AddRange(_allCell[startY++].GetCellWithForm(form[i].Shape, startX));
        }
        //High light all cells
        foreach (Cell item in newHighLight)
        {
            if (_highLightCell.Contains(item))
            {
                //Do nothing
                _highLightCell.Remove(item);
            }
            else
            {
                //Show
                item.ChangeSpriteCover(ValueData.BLOCK_COVERS[0]);
            }
        }
        //Turn off high light cells
        foreach (Cell item in _highLightCell)
        {
            item.HideCover();
        }
        _highLightCell = newHighLight;
    }

    private void DisHighLightCell(bool keepCover = false)
    {
        for (int i = _highLightCell.Count - 1; i >= 0; i--)
        {
            if (!keepCover)
                _highLightCell[i].HideCover();
            _highLightCell.RemoveAt(i);
        }
        _preHighLightPos = null;
    }

    public bool PlaceBlocks(BlockDataParam block)
    {
        if (_highLightCell.Count == 0 || !_isIdle)
        {
            return false;
        }
        _checkData = block;
        foreach (var item in _highLightCell)
        {
            item.ChangeSpriteBlock(block.NameBlock, block.DataType);
            item.ChangeSpriteCover(block.NameCover);
        }

        _isIdle = false;
        _steps = new Queue<Action>(_stepTemplate);
        NextProgress();

        return true;
    }
#endregion

#region Process result
    private void NextProgress()
    {
        NextProgress(false);
    }

    private void NextProgress(bool skipStep = false)
    {
        if (_steps.Count > 0 && !skipStep)
        {
            _steps.Dequeue().Invoke();
            return;
        }
        DisHighLightCell(true);
        _isIdle = true;
        _interactCtrl.RefreshNewBlocks();
    }

    private void ProcessCoverEff()
    {
        Invoke("NextProgress", _checkData.NameCover == ValueData.BLOCK_COVERS[1] ? 0.5f : 0);
        if (_checkData.NameCover == ValueData.BLOCK_COVERS[1])
        {
            foreach (var item in _highLightCell)
            {
                item.AnimGrass();
            }
        }
    }

    private void GetScoreAbleBlock()
    {
        int totalScore = 0;
        HashSet<Vector2Int> combineSet = new HashSet<Vector2Int>();
        //Check row
        for (int i = 0; i < _checkData.Height; i++)
        {
            bool allowScore = true;
            for (int j = 0; j < SIZE_BOARD; j++)
            {
                if (_allCell[_preHighLightPos.Value.y + i].CheckEmptyCell(j))
                {
                    allowScore = false;
                }
            }
            if (allowScore)
            {
                totalScore++;
                for (int j = 0; j < SIZE_BOARD; j++)
                {
                    combineSet.Add(new Vector2Int(j, _preHighLightPos.Value.y + i));
                }
            }
        }
        //Check col
        for (int i = 0; i < _checkData.Width; i++)
        {
            bool allowScore = true;
            
            for (int j = 0; j < SIZE_BOARD; j++)
            {
                if (_allCell[j].CheckEmptyCell(_preHighLightPos.Value.x + i))
                {
                    allowScore = false;
                }
            }
            if (allowScore)
            {
                totalScore++;
                for (int j = 0; j < SIZE_BOARD; j++)
                {
                    combineSet.Add(new Vector2Int(_preHighLightPos.Value.x + i, j));
                }
            }
        }
        if (combineSet.Count == 0)
        {
            NextProgress(true);
            return;
        }

        Vector2Int center = 
            (_preHighLightPos ?? Vector2Int.zero) + 
            new Vector2Int(
                (_checkData.Width - 1) / 2,
                (_checkData.Height - 1) / 2
            );

        foreach (var item in combineSet)
        {
            _allCell[item.y].ScoreCell(item.x, GetDistanceVal(center, item));
        }
        
        EffectScore(totalScore);
        Invoke("GetScoreAbleBlock", ValueData.INTERVAL_CELL_GASP * SIZE_BOARD + ValueData.SCORE_CELL_TIME);
    }
    #endregion

    private int GetDistanceVal(Vector2Int center, Vector2Int target)
    {
        target -= center;
        if (Math.Abs(target.x) > Math.Abs(target.y))
        {
            return target.x;
        }
        return target.y;
    }

    private void EffectScore(int number)
    {
        //Record Data
        GameControl.Instance.ScoreAction(number);

        //Blur image
        _colorCtrl.SetBaseColor(ValueData.COLOR_TYPE[_checkData.DataType]);
        _colorCtrl.ChangeByTime();

        //Came Shake
        _mainCam.transform.DOShakePosition(0.5f, new Vector3(0.3f, 0.3f, 0), 10);
    }
}
