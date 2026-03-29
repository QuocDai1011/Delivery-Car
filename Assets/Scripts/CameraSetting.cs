using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSetting : MonoBehaviour
{
    [SerializeField] private GameObject player;

    // Update is called once per frame
    void Update()
    {
        var positionXPlayer = player.transform.position.x;
        var positionYPlayer = player.transform.position.y;
        var positionZ = -10;
        transform.position = new Vector3(positionXPlayer, positionYPlayer, positionZ);
    }
}
