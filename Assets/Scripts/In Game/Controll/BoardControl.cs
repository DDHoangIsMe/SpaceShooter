using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardControl : MonoBehaviour
{
    private const int SIZE_BOARD = 8;

    [SerializeField]
    private GameObject _gridPref;

    private GameObject[][] _matrix;

    void Awake()
    {
        
    }

}
