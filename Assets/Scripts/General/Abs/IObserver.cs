using System.Collections;
using System.Collections.Generic;
using BlockQueue.Tool.Modul;
using UnityEngine;

public interface IObserver
{
    void Response(ISubject param);
}
