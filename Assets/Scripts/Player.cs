using System;
using System.Collections;
using System.Collections.Generic;
using DefaultNamespace;
using UnityEngine;

public class Player : MonoBehaviour
{
    private bool m_isStock = false;
    private SpriteRenderer m_spriteRenderer;
    private Drive m_drive;
    private int m_packageCount = 0;
    private int m_maxPackageCount = 6;

    private readonly Color hasStockColor = Color.red;
    private readonly Color notStockColor = Color.white;
    
    public static GameState m_gameState;
    [SerializeField] UIManager uIManager;
    
    // Start is called before the first frame update
    void Start()
    {
        m_spriteRenderer = GetComponent<SpriteRenderer>();
        m_drive = GetComponent<Drive>();
        
        AutoSetMaxPackageCount();
        
        uIManager.SetScoreText(m_packageCount, m_maxPackageCount);
    }

    public int MPackageCount
    {
        get => m_packageCount;
        set => m_packageCount = value;
    }

    public int MMaxPackageCount
    {
        get => m_maxPackageCount;
        set => m_maxPackageCount = value;
    }

    private void SetIsStock(bool isStock)
    {
        m_isStock = isStock;
    }

    private void IncreasePackageCount()
    {
        m_packageCount++;
        uIManager.SetScoreText(m_packageCount, m_maxPackageCount);
    }
    
    private int GetPackageCount() => m_packageCount;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Package") && m_isStock == false)
        {
            SetIsStock(true);
            uIManager.ShowStatusStockText(true);
            Destroy(other.gameObject);
            m_spriteRenderer.color = hasStockColor;
        }

        if (other.CompareTag("Destination") && m_isStock == true)
        {
            SetIsStock(false);
            uIManager.ShowStatusStockText(false);
            IncreasePackageCount();
            m_spriteRenderer.color = notStockColor;
        }

        if (other.CompareTag("IncreaseSpeed"))
        {
            StartCoroutine(IncreaseSpeed());
        }
    }

    private void AutoSetMaxPackageCount()
    {
        if (GamePlayManager.Level == 1)
        {
            m_maxPackageCount = 6;
        }else if (GamePlayManager.Level == 2)
        {
            m_maxPackageCount = 11;
        }
        else
        {
            m_maxPackageCount = 15;
        }
    }

    IEnumerator IncreaseSpeed()
    {
        if (m_drive.moveSpeed >= 13) yield break;
        
        m_drive.moveSpeed += 3f;
        
        Debug.Log(m_drive.moveSpeed);
        yield return new WaitForSeconds(2f);
        
        m_drive.moveSpeed -= 3f;
    }
}
