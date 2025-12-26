// using System.Collections;
// using System.Collections.Generic;
// using DG.Tweening;
// using TMPro;
// using UnityEngine;

// public abstract class CurrencyVisualBase<T> : SceneSingleton<T> where T : MonoBehaviour
// {
//     [SerializeField] protected int percent = 5;
//     [SerializeField] protected float intervalTime = 0.14f;
//     [SerializeField] protected List<TextMeshProUGUI> txt = new List<TextMeshProUGUI>();

//     protected List<int> _fixedVals = new List<int>();
//     protected List<int> _showVals = new List<int>();
//     protected List<Tween> _effectTxt = new List<Tween>();

//     protected override void Awake()
//     {
//         base.Awake();
//         for (int i = 0; i < txt.Count; i++)
//         {
//             _fixedVals.Add(0);
//             _showVals.Add(0);
//             _effectTxt.Add(txt[i].transform
//                         .DOScale(1.3f, 0.14f)
//                         .SetLoops(2, LoopType.Yoyo)
//                         .SetAutoKill(false));
//         }
//     }

//     protected void AddShow(int idx, int value, bool eff = true)
//     {
//         if (eff)
//         {
//             _effectTxt[idx].Restart();
//             _effectTxt[idx].Play();
//         }

//         _showVals[idx] += value;
//         if (_showVals[idx] > _fixedVals[idx])
//         {
//             _showVals[idx] = _fixedVals[idx];
//         }

//         txt[idx].text = DebugToolkit.ToStringNumb(_showVals[idx]);
//     }

//     public virtual void AddValue(int val, int key, Transform origin = null)
//     {
//         _fixedVals[key] += val;
//         UpdateVisual(key, val);
//     }

//     protected void UpdateVisual(int idx, int val, bool instance = false)
//     {
//         if (instance || val < 10)
//         {
//             AddShow(idx, val);
//             return;
//         }
//         StartCoroutine(UpdateVisualIE(idx, val));
//     }

//     private IEnumerator UpdateVisualIE(int idx, int val)
//     {
//         int gasp = val / percent;
//         AddShow(idx, val % percent);
//         for (int i = 0; i < percent; i++)
//         {
//             yield return new WaitForSeconds(intervalTime);
//             AddShow(idx, gasp);
//         }
//     }
// }