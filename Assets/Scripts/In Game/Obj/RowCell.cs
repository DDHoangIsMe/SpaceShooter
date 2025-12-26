using System.Collections.Generic;
using UnityEngine;

public class RowCell : RowBase<Cell>
{
    protected override string nameObj => ValueData.CELL_PATH;

    public void InitRow(int number)
    {
        for (int i = 0; i < number; i++)
        {
            AddBlock();
        }
    }

    public bool CheckAllFormEmpty(bool[] form, int startX)
    {
        foreach (var item in form)
        {
            if (!item)
            {
                startX++;
                continue;
            }
            if (!CheckEmptyCell(startX++))
            {
                return false;
            }
        }
        return true;
    }

    public List<Cell> GetCellWithForm(bool[] form, int startX)
    {
        List<Cell> result = new List<Cell>();
        foreach (var item in form)
        {
            if (item)
            {
                result.Add(_listBlock[startX]);
            }
            startX++;
        }
        return result;
    }
    public bool CheckEmptyCell(int idx) => _listBlock[idx].IsEmpty();
    
    public void HighLightCell(int idx)
    {
        //Todo: Delete later
        _listBlock[idx].ChangeSpriteCover("bubble");
    }

    public void DeHighLightCell(int idx)
    {
        _listBlock[idx].HideCover();
    }

    public void ScoreCell(int idx, int delay)
    {
        _listBlock[idx].ScoreCell(delay);
    }
}