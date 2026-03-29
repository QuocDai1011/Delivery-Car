using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePlayManager : MonoBehaviour
{
    private static int level = 1;
    
    public static int Level
    {
        get => level;
        set => level = value;
    }
}
