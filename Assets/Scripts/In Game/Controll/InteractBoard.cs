
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ResponseInteract
{
    public Transform Target;
    public StateInteract State;
    public ResponseInteract(Transform target, StateInteract state)
    {
        Target = target;
        State = state;
    }
}

public class InteractBlockParam
{
    public StateInteract State;
    public BlockInteract Blocks;
    public InteractBlockParam(StateInteract state, BlockInteract blocks)
    {
        State = state;
        Blocks = blocks;
    }
}

public class InteractBoard : AbstractControlObj<BlockInteract, InteractBlockParam>
{
    [SerializeField]
    private Transform[] _posPlace;

    private int _dragIdx;
    private bool _restartAble = true, _isEnd = false;

    void Start()
    {
        RefreshNewBlocks();
    }

    #region AbstractControlObj
    protected override void Awake()
    {
        //Todo: Change rate show cover
        BlockInitParam param = new BlockInitParam();
        param._coverGrassRate = 20;
        param._coverIceRate = 5;
        for (int i = 0; i < 3; i++)
        {
            BlockInteract blocks = PoolManage.Instance.GetObjFromPool(ValueData.RESOURCE_PATH_DEFAULT + ValueData.BLOCKS_PATH).GetComponent<BlockInteract>();
            blocks.gameObject.SetActive(true);
            blocks.transform.SetParent(transform);
            blocks.InitBlocks(param);
        }
        base.Awake();
    }

    public override void ListenEventInit(InteractBlockParam response, int value) { }

    public override void ListenEventInit(InteractBlockParam response)
    {
        Queue<BlockInteract> moveQueue = new Queue<BlockInteract>();
        for (int i = 0; i < _listObj.Count; i++)
        {
            if (_listObj[i] == response.Blocks && response.State != StateInteract.Choose)
            {
                _dragIdx = i;
                continue;
            }
            if (_listObj[i].gameObject.activeInHierarchy)
            {
                moveQueue.Enqueue(_listObj[i]);
            }
        }
        
        if (response.State == StateInteract.Drop)
        {
            //Add this block to List move
            SetIdxPos(ref moveQueue);
        }

        int idxPos = moveQueue.Count == 1 ? 0 : 1;
        while (moveQueue.Count > 0)
        {
            //Move
            switch (response.State)
            {
                case StateInteract.PickUp:
                    moveQueue.Dequeue().Response(new ResponseInteract(_posPlace[idxPos++], StateInteract.MoveLock));
                    break;
                case StateInteract.Drop:
                    moveQueue.Dequeue().Response(new ResponseInteract(_posPlace[idxPos++], StateInteract.Move));
                    break;
                case StateInteract.Choose:
                    moveQueue.Dequeue().Response(new ResponseInteract(_posPlace[idxPos++], StateInteract.Choose));
                    break;
                default:
                    moveQueue.Dequeue();
                    break;
            }
        }
        
        if (response.State == StateInteract.Choose || response.State == StateInteract.Trash)
        {//if there are no block left
            if (!_listObj.Any(x => x.gameObject.activeInHierarchy))
            {
                _restartAble = true;
                if (response.State == StateInteract.Trash)
                {
                    RefreshNewBlocks();
                }
                return;
            }
        }
    }
    #endregion

    public void RefreshNewBlocks()
    {
        if (_restartAble && !_isEnd)
        {
            for (int i = 0; i < _listObj.Count; i++)
            {
                _listObj[i].gameObject.SetActive(true);
                _listObj[i].Response(new ResponseInteract(_posPlace[i + 1], StateInteract.Scale));
                _listObj[i].UpdateNewBlocks();
            }
            _restartAble = false;
        }
    }

    //Ordering Queue
    private void SetIdxPos(ref Queue<BlockInteract> queue)
    {
        Vector3 pos = _listObj[_dragIdx].transform.position;
        int listIdxNew = 0;
        if (pos.y > transform.position.y)
        {
            Queue<BlockInteract> temp = new Queue<BlockInteract>();
            if (pos.x < transform.position.x)
            {
                temp.Enqueue(_listObj[_dragIdx]);
                foreach (var item in queue)
                {
                    temp.Enqueue(item);
                }
            }
            else
            {
                if (queue.Count > 0)
                {
                    listIdxNew = 1;
                    temp.Enqueue(queue.Dequeue());
                }
                    
                temp.Enqueue(_listObj[_dragIdx]);
                if (queue.Count > 0)
                    temp.Enqueue(queue.Dequeue());
            }
            queue = temp;
        }
        else
        {
            listIdxNew = 2;
            queue.Enqueue(_listObj[_dragIdx]);
        }
        ReOrderListObj(listIdxNew);
    }

    //Ordering _listObj
    private void ReOrderListObj(int orderVisual)
    {
        BlockInteract temp = _listObj[_dragIdx];
        _listObj.Remove(temp);
        for (int i = 0; i < _listObj.Count; i++)
        {
            if (_listObj[i].gameObject.activeInHierarchy)
            {
                orderVisual++;
            }
        }
        _listObj.Insert(Math.Clamp(orderVisual, 0, 2), temp);
    }

    public void EndGameEvent()
    {
        _isEnd = true;
        for (int i = 0; i < _listObj.Count; i++)
        {
            _listObj[i].Response(new ResponseInteract(null, StateInteract.EndGame));
        }
    }
}