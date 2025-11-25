using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardControl : MonoBehaviour
{
    private const int SIZE_BOARD = 8;

    [SerializeFields]
    private GameObject _gridPref;

    private GameObject[][];

    void Awake()
    {
        
    }

}
