
using System.Collections.Generic;
using DG.Tweening;
using SpaceShooter.Data;
using SpaceShooter.Model;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public enum StateInteract
{
    None,
    PickUp,
    Drop,
    Choose,
    Move,
    MoveLock,
    Scale,
    Trash,
    EndGame
}

public class BlockInitParam
{
    public int _coverGrassRate = 0;
    public int _coverIceRate = 0;
}

public class BlockDataParam
{
    public string NameBlock,NameCover;
    public int Width, Height, DataType;
}

public class BlockInteract : MonoBehaviour, IChildObj<InteractBlockParam>, IDragObject
{
    private const int SPEED_MOVE = 10;
    private const float FIXED_SIZE_IDLE = 0.7f;
    [SerializeField]
    private BoxCollider2D _thisCollider;
    [SerializeField]
    private SortingGroup _sortGroup;
    [SerializeField]
    private RectTransform _rectRoot;

    private System.Action<InteractBlockParam> _callBack;
    private List<RowBlock> _rowBlocks = new List<RowBlock>();
    private int _grassRate;
    private int _iceRate;

    private bool _isActive = true;
    private bool _isTrash = false;
    private Tweener _eff;

    private ModelBlocks _form;
    public ModelBlocks FormData {get => _form;}
    private BlockDataParam _blockData;
    private ParticleSystem _effectAppear;


    #region IChildObj
    public void Init(System.Action<InteractBlockParam> param)
    {
        _callBack = param;
    }

    public void Response<T>(T param)
    {
        if (param is ResponseInteract val)
        {
            switch (val.State)
            {
                case StateInteract.Move:
                    // SetActiveCollider(true);
                    MoveBlocksTo(val.Target);
                    break;
                case StateInteract.MoveLock:
                    // SetActiveCollider(false);
                    MoveBlocksTo(val.Target);
                    break;
                case StateInteract.Choose:
                    // SetActiveCollider(false);
                    break;
                case StateInteract.Scale:
                    // SetActiveCollider(true);
                    MoveBlocksTo(val.Target, true);
                    break;
                case StateInteract.EndGame:
                    if (gameObject.activeInHierarchy)
                    {
                        _eff.Kill();
                        gameObject.GetComponent<BoxCollider2D>().enabled = false;
                        
                        transform.DOScale(0, 0.2f).SetEase(Ease.InBack);
                        PlayEffect();
                    }
                    break;
            }
        }
    }

    public void Dispose()
    {
        
    }
    #endregion

    #region IDragObj
    public void NotifyDrag(DragActionEnum param)
    {
        // Block being choose
        switch (param)
        {
            case DragActionEnum.Dragging:
                _eff.Kill();
                transform.localScale = Vector3.one;
                _sortGroup.sortingOrder = 5;
                _callBack(new InteractBlockParam(StateInteract.PickUp, this));
                break;
            case DragActionEnum.Move:
                BoardControl.Instance.UpdateBlockDragging(this);
                break;
            case DragActionEnum.Drop:
                // Todo: Check valid on board
                transform.localScale = Vector3.one * FIXED_SIZE_IDLE;
                if (BoardControl.Instance.PlaceBlocks(_blockData))
                {
                    gameObject.SetActive(false);
                    _callBack(new InteractBlockParam(StateInteract.Choose, this));
                }
                else if (_isTrash)
                {
                    TrashBlock();
                    _callBack(new InteractBlockParam(StateInteract.Trash, this));
                }
                else
                {
                    _callBack(new InteractBlockParam(StateInteract.Drop, this));
                }
                break;
        }
        
    }
    #endregion

    #region Mono
    void Awake()
    {
        if (_thisCollider == null)
        {
            _thisCollider = gameObject.GetComponent<BoxCollider2D>();
        }
        if (_sortGroup == null)
        {
            _sortGroup = gameObject.GetComponent<SortingGroup>();
        }
        _blockData = new BlockDataParam();
        _effectAppear = PoolManage.Instance.GetObjFromPool(ValueData.RESOURCE_PATH_DEFAULT + ValueData.EFEECT_INTERACT_BLOCK).GetComponent<ParticleSystem>();
        _effectAppear.gameObject.SetActive(true);
        _effectAppear.Pause();
    }
    void OnDisable()
    {
        if (_rowBlocks != null)
        {
            foreach (RowBlock row in _rowBlocks)
            {
                row?.gameObject.SetActive(false);
            }
            _rowBlocks.Clear();
        }
        
    }
    #endregion

    #region Block
    //Create Block
    public void InitBlocks(BlockInitParam param)
    {
        _grassRate = param._coverGrassRate;
        _iceRate = param._coverIceRate + _grassRate;
    }

    public void UpdateNewBlocks()
    {
        //Random
        int randomIdxShape = Random.Range(0, GameControl.Instance.ShapeBlocks.Count);
        int randomCover = Random.Range(0, 100);
        int randomBlock = Random.Range(0, ValueData.BLOCK_COLORS.Length);
        int randomType = Random.Range(1, ValueData.BLOCK_TYPES.Length);

        string blockType = ValueData.BLOCK_COLORS[randomBlock] + ValueData.BLOCK_TYPES[randomType];
        string coverType = "";
        if (randomCover < _grassRate)
        {
            coverType = ValueData.BLOCK_COVERS[(int)CoverEnum.Grass];
        }
        else if (randomCover < _iceRate)
        {
            coverType = ValueData.BLOCK_COVERS[(int)CoverEnum.Ice];
        }

        //Create Row
        _form = GameControl.Instance.ShapeBlocks[randomIdxShape];
        foreach (var row in _form.Format)
        {
            RowBlock newRow = PoolManage.Instance.GetObjFromPool(ValueData.RESOURCE_PATH_DEFAULT + ValueData.ROW_BLOCK_PATH).GetComponent<RowBlock>();
            newRow.transform.SetParent(transform);
            newRow.transform.SetAsLastSibling();

            newRow.gameObject.SetActive(true);
            _rowBlocks.Add(newRow);
            newRow.InitRow(row, blockType, coverType);
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(_rectRoot);

        //data infor
        _blockData.NameBlock = blockType;
        _blockData.NameCover = coverType;
        _blockData.Width = _form.Width;
        _blockData.Height = _form.Height;
        _blockData.DataType = randomBlock;

        //Colider
        _thisCollider.size = new Vector2((float)_form.Width / 2, (float)_form.Height / 2);
        PlayEffect();
    }

    private void MoveBlocksTo(Transform target, bool isInstance = false)
    {
        Vector3 pos = target.position;
        if (isInstance)
        {
            transform.position = pos;
            return;
        }
        _eff = transform.DOMove(pos, GetTimeMove(pos)).OnComplete(() => { _sortGroup.sortingOrder = 3; });
    }
    #endregion

    private void PlayEffect()
    {
        _effectAppear.Play(true);
        _effectAppear.transform.position = transform.position;
    }

    private float GetTimeMove(Vector3 target) => Mathf.Min(Vector3.Distance(transform.position, target) / SPEED_MOVE, 1);

#region Collider Trash
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("InteractOption"))
        {
            _isTrash = true;
            GameControl.Instance.ColliderEnter(StateTrash.In);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("InteractOption"))
        {
            _isTrash = false;
            GameControl.Instance.ColliderEnter(StateTrash.Out);
        }
    }

    void TrashBlock()
    {
        gameObject.SetActive(false);
        GameControl.Instance.ColliderEnter(StateTrash.Trash);
    }
#endregion
}