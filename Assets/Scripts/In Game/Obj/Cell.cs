

using System.Collections;
using DG.Tweening;
using UnityEngine;

public class Cell : Block
{
    private string _blockData = "", _coverData = "";
    public string BlockData { get => _blockData; }
    public string CoverData { get => _coverData; }

    private GameObject _waterEff;

#region Block
    public override void ChangeSpriteBlock(string name, int type = 0)
    {
        base.ChangeSpriteBlock(name, type);
        _blockData = name;
    }

    public override void ChangeSpriteCover(string name)
    {
        if (!_cover.gameObject.activeInHierarchy)
        {
            _cover.gameObject.SetActive(true);
        }
        if (_coverData != name)
        {
            _cover.sprite = GameControl.Instance.GetSpriteBlock(name);
            if (name != ValueData.BLOCK_COVERS[1])
            {
                _coverData = name;
            }
            else
            {
                //Todo: play Animation
            }
        }
    }

    public override void HideBlock()
    {
        _blockData = "";
        base.HideBlock();
    }

    public override void HideCover()
    {
        _coverData = "";
        base.HideCover();
    }
#endregion

    public bool IsEmpty() => _blockData == "";

#region Score
    public void ScoreCell(int delay)
    {
        Invoke("ScoreCellDelay", delay * ValueData.INTERVAL_CELL_GASP);
    }

    private void ScoreCellDelay()
    {
        if (_coverData == ValueData.BLOCK_COVERS[2])
        {
            ChangeSpriteCover("ice02");
            ShowEffectWaterBlast();
        }
        else if (_coverData != "")
        {
            HideCover();
            ShowEffectWaterBlast();
        }
        else
        {
            if (!GameManage.Instance.IsEndless)
            {
                GameControl.Instance.RecordType(_typeBlockData);
            }
            
            _block.transform.DOScale(0, ValueData.SCORE_CELL_TIME).SetEase(Ease.InBack).OnComplete(() =>
            {
                _block.transform.localScale = Vector3.one;
                HideBlock();
            }).Play();
            ShowEffect();
        }
    }
#endregion

#region Eff
    private void ShowEffect()
    {
        GameObject eff = PoolManage.Instance.GetObjFromPool(ValueData.RESOURCE_PATH_DEFAULT + ValueData.EFFECT_SCORE_BLOCK_PATH, 8);
        eff.transform.position = transform.position;
        eff.SetActive(true);
        ChangeSpriteEffect temp = eff.GetComponent<ChangeSpriteEffect>();
        temp.ChangeColor(_typeBlockData);
        temp.ChangeSprite(_blockData);
    }

    private void ShowEffectWaterBlast()
    {
        _waterEff = PoolManage.Instance.GetObjFromPool(ValueData.RESOURCE_PATH_DEFAULT + ValueData.WATER_BLAST, 8);
        _waterEff.transform.position = transform.position;
        _waterEff.SetActive(true);
        _waterEff.GetComponent<ParticleSystem>().Play(true);

        Invoke("ShowEffectWaterBlastComplete", 1);
    }

    private void ShowEffectWaterBlastComplete()
    {
        _waterEff.SetActive(false);
    }

    public void AnimGrass()
    {
        StartCoroutine(AnimGrassIE());
    }

    private IEnumerator AnimGrassIE()
    {
        ChangeSpriteCover(ValueData.BLOCK_COVERS[1]);
        yield return new WaitForSeconds(0.06f);
        ChangeSpriteCover("grass02");
        yield return new WaitForSeconds(0.07f);
        ChangeSpriteCover("grass03");
        yield return new WaitForSeconds(0.05f);
        HideCover();
    }
#endregion
}