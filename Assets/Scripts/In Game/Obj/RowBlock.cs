using System.Collections;
using System.Collections.Generic;
using SpaceShooter.Model;
using UnityEngine;

public class RowBlock : RowBase<Block>
{
    protected override string nameObj => ValueData.BLOCK_PATH;
    private ModelBlockForm _rowData;

    public void InitRow(ModelBlockForm param, string name, string cover = null)
    {
        _rowData = param;
        foreach (var item in _rowData.Shape)
        {
            Block block = AddBlock();
            if (item) //Visible block
            {
                block.ChangeSpriteBlock(name);
                if (cover != null && cover != "")
                {
                    block.ChangeSpriteCover(cover);
                }
            }
        }
    }
}
