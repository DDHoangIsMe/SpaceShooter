using UnityEngine;
using TMPro;
using UnityEngine.UI;
using SpaceShooter.Data;
using SpaceShooter.Model;
using System.Linq;
using EasyTextEffects;

public class RecordTableControl : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _scoreTxt, _highScoreTxt, _stepTxt;
    [SerializeField]
    private GameObject[] _targetsObj, _targetCheck;
    [SerializeField]
    private TextMeshProUGUI[] _targetsTxt;
    [SerializeField]
    private Image[] _targetIcon;

    public int Score { get => _score; }
    public int CompletedTarget { get => _targets - _completeTargets; }

    private int _score = 0, _highScore = 0, _step = 10, _level = 1, _completeTargets = 0, _targets = 0;
    private int[] _types, _cur, _max;
    private bool _isExceed = false;

    void Awake()
    {
        GainHighScore(GameManage.Instance.HihgScore);
        
        //Get target data 
        DataPlayfab.TargetsData = LoadData.LoadAllTypeFromResources<ModelTargetsData>("Json/TemporaryTargets").ToArray();
        _level = (GameManage.Instance.Level - 1) % DataPlayfab.TargetsData.Length;
        _step = DataPlayfab.TargetsData[_level].Step;
    }

    void Start()
    {
        if (GameManage.Instance.IsEndless)
        {
            return;
        }
        _types = new int[DataPlayfab.TargetsData[_level].Targets.Length];
        _cur = new int[_types.Length];
        _max = new int[_types.Length];
        for (int i = 0; i < DataPlayfab.TargetsData[_level].Targets.Length; i++)
        {
            _types[i] = DataPlayfab.TargetsData[_level].Targets[i].Type;
            _max[i] = DataPlayfab.TargetsData[_level].Targets[i].Quantity;
            
            _targetsObj[i].SetActive(true);
            _targetIcon[i].sprite = GameControl.Instance.GetSpriteBlock(ValueData.BLOCK_COLORS[_types[i]] + ValueData.BLOCK_TYPES[0]);
            UpdateCurrent(i);
            _targets++;
        }
    }

    private void UpdateCurrent(int idx)
    {
        if (_cur[idx] == _max[idx])
        {
            _completeTargets++;
            _targetCheck[idx].SetActive(true);
            // _targetsTxt[idx].gameObject.SetActive(false);

            if (_completeTargets == _types.Length)
            {
                GameControl.Instance.EndGame(StateEndGame.Win);
            }
        }
        _targetsTxt[idx].text = _cur[idx].ToString() + "/" + _max[idx].ToString();
    }

    public void OnGainScore(int score)
    {
        _score += score;
        if (_score > _highScore)
        {
            GainHighScore(_score);
            GameManage.Instance.HihgScore = _highScore;
        }

        //Visual
        _scoreTxt.text = _score.ToString();
        _scoreTxt.GetComponent<TextEffect>().Refresh();
    }

    private void GainHighScore(int max)
    {
        _highScore = max;
        _highScoreTxt.text = _highScore.ToString();
    }

    public void UseStep()
    {
        AddStep(-1);
        if (_step == 0)
        {
            GameControl.Instance.EndGame(StateEndGame.Loose);
        }
    }

    public void AddStep(int val = 10)
    {
        _step += val;
        _stepTxt.text = _step.ToString();
    }

    public void ScoreBlock(int type)
    {
        int index = System.Array.IndexOf(_types, type);
        if (index != -1)
        {
            if (_cur[index] < _max[index])
            {
                _cur[index]++;
                UpdateCurrent(index);
            }
        }
    }
}