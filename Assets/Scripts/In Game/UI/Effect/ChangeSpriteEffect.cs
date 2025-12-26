
using UnityEngine;

public class ChangeSpriteEffect : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem _pSObj;
    [SerializeField]
    private ParticleSystem[] _pSColor;

    public void ChangeSprite(string name)
    {
        _pSObj.textureSheetAnimation.RemoveSprite(0);
        _pSObj.textureSheetAnimation.AddSprite(GameControl.Instance.GetSpriteBlock(name)); 
        
        _pSObj.Play(true);
        Invoke("SetOff", 1);
    }

    public void ChangeColor(int typeColor)
    {
        foreach (var item in _pSColor)
        {
            var mainModule = item.main;
            mainModule.startColor = new ParticleSystem.MinMaxGradient(ValueData.COLOR_TYPE[typeColor]);
        }
    }

    private void SetOff()
    {
        gameObject.SetActive(false);
    }
}
