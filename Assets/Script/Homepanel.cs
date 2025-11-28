using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Homepanel : MonoBehaviour
{
    public GlassMovement glassMovement;
    public GameObject Home, GameUi, Gameplay;
    
    void Start()
    {
        Gameplay.SetActive(false);
        GameUi.SetActive(false);
        Home.SetActive(true);
    }

    public void PlayBTnClick()
    {
        Home.SetActive(false);
        GameUi.SetActive(true);
        Gameplay.SetActive(true);
    }

    public void BackBtnClick()
    {
        glassMovement.ResetData();
        Gameplay.SetActive(false);
        GameUi.SetActive(false);
        Home.SetActive(true);
    }
}
