using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//using DG.Tweening;

public class GlassMovement : MonoBehaviour
{
    enum GameStatus
    {
        GameInit,
        GameStart,
        GameEnd
    }

    enum GameMode
    {
        ThreeCup,
        FourCup
    }

    static GameStatus gameStatus;
    static GameMode gameMode;
    public GameObject GameModeSetObject, minus_btn, plus_btn, Tap_Bet_manag_obj, Play_again_btn;
    public Text stage, coin, BetValue, gamestatus, enoghttext;
    public int[] BetArray = { 20, 50, 100 };
    int TotalCup = 3, BetAmount = 20, BetIndex = 0, Time_movement = 10;
    float waiting = 0.7f;
    public GameObject[] Cups;
    [SerializeField]
    GameObject[] Cups_temp, Cups_temp1;
    public Transform[] Cup_posi;
    public Transform[] sub_point_1_2, sub_point_2_1, sub_points_1_3, sub_points_3_1, sub_points_2_3, sub_points_3_2, sub_points_3_4, sub_points_4_3, sub_points_2_4, sub_points_4_2, sub_points_1_4, sub_points_4_1;
    [SerializeField]
    float speed;
    [SerializeField]
    float waiting1;
    [SerializeField]
    float Timeperiod;
    int CurrentCup, ChangeWith_cup;

    IEnumerator Start()
    {
        //PlayerPrefs.DeleteAll();
        //PlayerPrefs.SetInt("Level", 18);
        //PlayerPrefs.SetFloat("waiting", 0.17f);
        //PlayerPrefs.SetFloat("Speed", 0.17f);
        //PlayerPrefs.SetInt("Time_movement", 30);
        //PlayerPrefs.SetInt("Level", 1);
        enoghttext.text = "";
        Play_again_btn.SetActive(false);
        Tap_Bet_manag_obj.SetActive(true);
        Tap_Bet_manag_obj.GetComponent<Animator>().enabled = true;
        Tap_Bet_manag_obj.transform.GetChild(1).GetComponent<Button>().interactable = false;
        Tap_Bet_manag_obj.GetComponent<Animator>().Play("TapToPlayDisplayAnim", -1, 0);

        CurrentCup = 1;
        ChangeWith_cup = 0;
        path1 = sub_point_2_1;
        path2 = sub_point_1_2;
        setGAme_MOde();

        Cups_temp = new GameObject[4];
        Cups_temp1 = new GameObject[4];
        BetIndex = 0;
        BetAmount = BetArray[BetIndex];

        BetValue.text = BetAmount.ToString();

        stage.text = "Stage " + PlayerPrefs.GetInt("Level", 1).ToString();
        coin.text = PlayerPrefs.GetInt("Coin", 500).ToString();

        for (int l = 0; l < Cups.Length; l++)
            Cups_temp[l] = Cups[l];
        Set_interactable(false);
        Cups[1].GetComponent<Animator>().Play("CupUpAnim", -1, 0);
        yield return new WaitForSeconds(2f);
        Cups[1].GetComponent<Animator>().Play("CupDownAnim", -1, 0);
        yield return new WaitForSeconds(1f);
        Tap_Bet_manag_obj.transform.GetChild(1).GetComponent<Button>().interactable = true;

        //Cups_temp1 = new GameObject[Cups.Length];
        //for (int l = 0; l < Cups.Length; l++)
        //    Cups_temp1[l] = Cups_temp[l];

        //GameObject a = Cups_temp1[CurrentCup];
        //Cups_temp.SetValue(Cups_temp1[ChangeWith_cup], CurrentCup);
        //Cups_temp.SetValue(a, ChangeWith_cup);
    }

    public void ChooseBetAmont(int index)
    {
        if (index == 1)
        {
            BetIndex++;
            if (BetIndex >= 3)
            {
                BetIndex = 2;
                return;
            }
            BetAmount = BetArray[BetIndex];
            BetValue.text = BetAmount.ToString();
        }
        else
        {
            BetIndex--;
            if (BetIndex <= -1)
            {
                BetIndex = 0;
                return;
            }
            BetAmount = BetArray[BetIndex];
            BetValue.text = BetAmount.ToString();
        }
    }

    public void ResetData()
    {
        PlayerPrefs.SetInt("Level", 1);
        PlayerPrefs.SetInt("Coin", 500);
        stage.text = "Stage " + PlayerPrefs.GetInt("Level", 1).ToString();
        coin.text = PlayerPrefs.GetInt("Coin", 500).ToString();
        enoghttext.text = "";
        PlayerPrefs.SetFloat("Speed", 0.7f);
        PlayerPrefs.SetFloat("waiting", 0.7f);
        Play_again_btn.SetActive(false);
        Tap_Bet_manag_obj.SetActive(true);
        PlayerPrefs.DeleteAll();
        Tap_Bet_manag_obj.GetComponent<Animator>().enabled = true;
        Tap_Bet_manag_obj.GetComponent<Animator>().Play("TapToPlayDisplayAnim", -1, 0);
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
        //Tap_Bet_manag_obj.transform.GetChild(2).gameObject.SetActive(true);
    }

    public void taptostart()
    {
        stage.text = "Stage " + PlayerPrefs.GetInt("Level", 1).ToString();
        coin.text = PlayerPrefs.GetInt("Coin", 500).ToString();
        gameStatus = GameStatus.GameStart;
        Tap_Bet_manag_obj.GetComponent<Animator>().enabled = true;
        Tap_Bet_manag_obj.GetComponent<Animator>().Play("BetOptionAnim", -1, 0);
        StartCoroutine(CupMovement());
    }

    public void setGAme_MOde()
    {
        if (PlayerPrefs.GetInt("Level") <= 10)
        {
            gameMode = GameMode.ThreeCup;
            TotalCup = 3;
            Cups[3].SetActive(false);

            GameModeSetObject.GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
            GameModeSetObject.GetComponent<RectTransform>().offsetMax = new Vector2(0, 0);
        }
        else
        {
            gameMode = GameMode.FourCup;
            TotalCup = 4;

            Cups[3].SetActive(true);

            GameModeSetObject.GetComponent<RectTransform>().offsetMin = new Vector2(-185, 0);
            GameModeSetObject.GetComponent<RectTransform>().offsetMax = new Vector2(-185, 0);
        }
    }

    private void Update()
    {
        StopTimer();
        // print((int)Time.time);
        //if (Time.time > 10 && gameStatus == GameStatus.GameStart)
        //{
        //    gameStatus = GameStatus.GameEnd;
        //}
    }

    public float timer = 0.0f;
    public int seconds;
    //public bool keepTiming = true;

    public void StopTimer()
    {
        if (gameStatus == GameStatus.GameStart)
        {
            // seconds
            timer += Time.deltaTime;
            // turn float seonds to int
            seconds = (int)(timer % 60);
            // print(seconds);
        }

        if (seconds > PlayerPrefs.GetInt("Time_movement", 10) && gameStatus == GameStatus.GameStart)
        {
            // stop and record time
            // keepTiming = false;
            gameStatus = GameStatus.GameEnd;

            Set_interactable(true);
            // print("end--" + seconds);
        }
    }

    public Transform[] path1, path2;

    void OnDrawGizmos()
    {
        //iTween.DrawPath(path);
    }

    IEnumerator CupMovement()
    {
        //  print("CurrentCup---->>" + CurrentCup + " , " + Cups_temp[CurrentCup] + "-------------------------------------------ChangeWith_cup-->> " + ChangeWith_cup + " , " + Cups_temp[ChangeWith_cup]);
        speed = PlayerPrefs.GetFloat("Speed", 0.7f);
        waiting1 = PlayerPrefs.GetFloat("waiting", 0.7f);
        Timeperiod = PlayerPrefs.GetInt("Time_movement", 10);
        print("Wait----- >>> " + PlayerPrefs.GetFloat("Speed", 0.7f));
        print("speed----- >>> " + PlayerPrefs.GetFloat("waiting", 0.7f));
        print("Timeperiod----- >>> " + PlayerPrefs.GetInt("Time_movement", 10));

        //for (int i = 0; i < Cups_temp.Length; i++)
        //{
        //    if (i == CurrentCup)
        //    {
        //        Cups_temp[i].GetComponent<Canvas>().sortingOrder = 5;
        //    }
        //    else if (i == ChangeWith_cup)
        //    {
        //        Cups_temp[i].GetComponent<Canvas>().sortingOrder = 1;
        //    }
        //    else
        //    {
        //        Cups_temp[i].GetComponent<Canvas>().sortingOrder = 3;
        //    }
        //}
        iTween.MoveTo(Cups_temp[CurrentCup], iTween.Hash("path", path1, "time", PlayerPrefs.GetFloat("Speed", 0.7f), "easetype", iTween.EaseType.linear, "looptype", iTween.LoopType.none, "movetopath", false));
        iTween.MoveTo(Cups_temp[ChangeWith_cup], iTween.Hash("path", path2, "time", PlayerPrefs.GetFloat("Speed", 0.7f), "easetype", iTween.EaseType.linear, "looptype", iTween.LoopType.none, "movetopath", false));
        yield return new WaitForSeconds(speed);

        GameObject a = Cups_temp[CurrentCup];
        Cups_temp.SetValue(Cups_temp[ChangeWith_cup], CurrentCup);
        Cups_temp.SetValue(a, ChangeWith_cup);

        int r = Random.Range(0, TotalCup);

        if (r == 0)
        {
            CurrentCup = r;
            // print("CurrentCup==r== > " + r);
        }
        else
        {
            CurrentCup = ChangeWith_cup;
            // print("CurrentCup== else== > " + CurrentCup);
        }

        r = Random.Range(0, TotalCup);
        //print("ChangeWith_cup_temo--->" + r);
        if (r != CurrentCup)
        {
            ChangeWith_cup = r;
        }
        else
        {
            if (r < TotalCup - 1)
            {
                ChangeWith_cup = r + 1;
            }
            else
            {
                r = Random.Range(0, TotalCup - 1);
                ChangeWith_cup = r;
            }
        }

        //    print("r--->> " + r + "================ChangeWith_cup_temo----------- --->" + ChangeWith_cup);

        // if (r == 1 || r == 2)
        // {
        // print("if_ ---CurrentCup> " + CurrentCup);
        if (CurrentCup == 0)
        {
            if (ChangeWith_cup == 1)
            {
                path1 = sub_point_1_2;
                path2 = sub_point_2_1;
            }
            if (ChangeWith_cup == 2)
            {
                path1 = sub_points_1_3;
                path2 = sub_points_3_1;
            }

            if (ChangeWith_cup == 3)
            {
                path1 = sub_points_1_4;
                path2 = sub_points_4_1;
            }
        }

        if (CurrentCup == 1)
        {
            if (ChangeWith_cup == 0)
            {
                path1 = sub_point_2_1;
                path2 = sub_point_1_2;

            }
            if (ChangeWith_cup == 2)
            {
                path1 = sub_points_2_3;
                path2 = sub_points_3_2;
            }
            if (ChangeWith_cup == 3)
            {
                path1 = sub_points_2_4;
                path2 = sub_points_4_2;
            }
        }

        if (CurrentCup == 2)
        {
            if (ChangeWith_cup == 0)
            {
                path1 = sub_points_3_1;
                path2 = sub_points_1_3;

            }
            if (ChangeWith_cup == 1)
            {
                path1 = sub_points_3_2;
                path2 = sub_points_2_3;

            }

            if (ChangeWith_cup == 3)
            {
                path1 = sub_points_3_4;
                path2 = sub_points_4_3;
            }
        }

        if (CurrentCup == 3)
        {
            if (ChangeWith_cup == 0)
            {
                path1 = sub_points_4_1;
                path2 = sub_points_1_4;

            }
            if (ChangeWith_cup == 1)
            {
                path1 = sub_points_4_2;
                path2 = sub_points_2_4;

            }
            if (ChangeWith_cup == 2)
            {
                path1 = sub_points_4_3;
                path2 = sub_points_3_4;
            }
        }
        //}
        //else
        //{

        //    print("else ==== CurrentCup> " + CurrentCup);
        //    if (CurrentCup == 0)
        //    {
        //        path1 = sub_points_2_3;
        //        path2 = sub_points_3_2;
        //    }
        //    if (CurrentCup == 1)
        //    {
        //        path1 = sub_points_1_3;
        //        path2 = sub_points_3_1;
        //    }
        //    if (CurrentCup == 2)
        //    {
        //        path1 = sub_point_1_2;
        //        path2 = sub_point_2_1;
        //    }
        //}

        //Cups_temp1 = new GameObject[Cups.Length];
        //for (int l = 0; l < Cups.Length; l++)
        //Cups_temp1[l] = Cups_temp[l];
        // Cups_temp1 = Cups_temp;

        //   print("new CurrentCup ----- >>>>>>  " + CurrentCup + "----new-ChangeWith_cup--- > " + ChangeWith_cup);
        //GameObject a = Cups_temp[CurrentCup];
        //Cups_temp.SetValue(Cups_temp[ChangeWith_cup], CurrentCup);
        //Cups_temp.SetValue(a, ChangeWith_cup);

        yield return new WaitForSeconds(PlayerPrefs.GetFloat("waiting", 0.7f));
        if (gameStatus == GameStatus.GameStart)
        {
            if (CurrentCup < ChangeWith_cup)
            {
                Cups_temp[ChangeWith_cup].GetComponent<Canvas>().sortingOrder = 6;
                Cups_temp[CurrentCup].GetComponent<Canvas>().sortingOrder = 2;
            }
            else
            {
                Cups_temp[CurrentCup].GetComponent<Canvas>().sortingOrder = 6;
                Cups_temp[ChangeWith_cup].GetComponent<Canvas>().sortingOrder = 2;
            }

            for (int i = 0; i < Cups_temp.Length; i++)
            {
                if (i != CurrentCup && i != ChangeWith_cup)
                {
                    Cups_temp[i].GetComponent<Canvas>().sortingOrder = 4;
                }
            }
            StartCoroutine(CupMovement());
        }

        //enum PathStatus
        //{
        //    path_1_2,
        //    path_1_3,
        //    path_2_3
        //}
        //public GameObject[] Cups;
        //public Transform[] Cup_posi;
        //public Transform[] sub_point_1_2, sub_point_2_1;
        //Tween t_1_2, t_2_1;
        //int speed = 1;
        //private void Awake()
        //{
        //    //t_1_2 = transform.DOMove(new Vector3(0, 0, 0), 1);
        //}
        //// Start is called before the first frame update
        //void Start()
        //{

        //    StartCoroutine(Change_path_1_2());

        //}

        //// Update is called once per frame
        //void Update()
        //{
        //    //print("complete---- >>> " + t1.IsPlaying());
        //}

        //IEnumerator Change_path_1_2()
        //{
        //    yield return new WaitForSeconds(speed);
        //    Tween t1 = Cups[0].transform.DOMove(sub_point_1_2[0].transform.position, speed);
        //    Tween t2 = Cups[1].transform.DOMove(sub_point_2_1[0].transform.position, speed);
        //    yield return new WaitForSeconds(speed);
        //    Tween t3 = Cups[0].transform.DOMove(sub_point_1_2[1].transform.position, speed);
        //    Tween t4 = Cups[1].transform.DOMove(sub_point_2_1[1].transform.position, speed);
        //    //yield return new WaitForSeconds(speed);
        //    //t1.IsComplete();
        //}
    }

    public void ClickOnCup(GameObject obj)
    {
        StartCoroutine(CLickHandlerOnCup(obj));
    }

    public void Set_interactable(bool status)
    {
        for (int i = 0; i < Cups.Length; i++)
        {
            Cups[i].gameObject.GetComponent<Button>().interactable = status;
        }

        minus_btn.GetComponent<Button>().interactable = status;
        plus_btn.GetComponent<Button>().interactable = status;

    }

    IEnumerator CLickHandlerOnCup(GameObject obj)
    {
        Set_interactable(false);
        print("click on --- >>> " + obj.name);
        if (obj.GetComponent<Image>().enabled)
        {
            print("l;evel---- >>" + PlayerPrefs.GetInt("Level", 1) + "---------- >>>" + PlayerPrefs.GetFloat("waiting", 0.70f));

            obj.GetComponent<Animator>().Play("CupUpAnim", -1, 0);
            PlayerPrefs.SetInt("Coin", PlayerPrefs.GetInt("Coin", 500) + BetAmount);
            coin.text = PlayerPrefs.GetInt("Coin", 500).ToString();
            PlayerPrefs.SetInt("Level", PlayerPrefs.GetInt("Level", 1) + 1);
            stage.text = "Stage " + PlayerPrefs.GetInt("Level", 1).ToString();

            if (PlayerPrefs.GetInt("Level", 1) <= 10)
            {
                PlayerPrefs.SetFloat("waiting", 0.7f - (0.05f * PlayerPrefs.GetInt("Level", 1)));
                PlayerPrefs.SetFloat("Speed", 0.7f - (0.05f * PlayerPrefs.GetInt("Level", 1)));
                if (PlayerPrefs.GetInt("Level", 1) <= 3)
                {
                    PlayerPrefs.SetInt("Time_movement", 10);

                }
                else if (PlayerPrefs.GetInt("Level", 1) <= 6)
                {
                    PlayerPrefs.SetInt("Time_movement", 15);
                }
                else
                {
                    PlayerPrefs.SetInt("Time_movement", 20);
                }

                //PlayerPrefs.SetFloat("waiting", PlayerPrefs.GetFloat("waiting", 0.70f) - 0.05f);
                //PlayerPrefs.SetFloat("Speed", PlayerPrefs.GetFloat("Speed", 0.70f) - 0.05f);
            }
            else
            {
                switch (PlayerPrefs.GetInt("Level", 1))
                {
                    case 11:
                        Cups_temp[3] = Cups[3];

                        PlayerPrefs.SetFloat("waiting", 0.4f);
                        PlayerPrefs.SetFloat("Speed", 0.4f);
                        PlayerPrefs.SetInt("Time_movement", 20);
                        break;
                    case 12:
                        PlayerPrefs.SetFloat("waiting", 0.36f);
                        PlayerPrefs.SetFloat("Speed", 0.36f);
                        PlayerPrefs.SetInt("Time_movement", 22);
                        break;
                    case 13:
                        PlayerPrefs.SetFloat("waiting", 0.32f);
                        PlayerPrefs.SetFloat("Speed", 0.32f);
                        PlayerPrefs.SetInt("Time_movement", 23);
                        break;
                    case 14:
                        PlayerPrefs.SetFloat("waiting", 0.28f);
                        PlayerPrefs.SetFloat("Speed", 0.28f);
                        PlayerPrefs.SetInt("Time_movement", 25);
                        break;
                    case 15:
                        PlayerPrefs.SetFloat("waiting", 0.25f);
                        PlayerPrefs.SetFloat("Speed", 0.25f);
                        PlayerPrefs.SetInt("Time_movement", 25);
                        break;
                    case 16:
                        PlayerPrefs.SetFloat("waiting", 0.22f);
                        PlayerPrefs.SetFloat("Speed", 0.22f);
                        PlayerPrefs.SetInt("Time_movement", 30);
                        break;
                    case 17:
                        PlayerPrefs.SetFloat("waiting", 0.20f);
                        PlayerPrefs.SetFloat("Speed", 0.20f);
                        PlayerPrefs.SetInt("Time_movement", 30);
                        break;
                    case 18:
                        PlayerPrefs.SetFloat("waiting", 0.20f);
                        PlayerPrefs.SetFloat("Speed", 0.20f);
                        PlayerPrefs.SetInt("Time_movement", 30);
                        break;
                    case 19:
                        PlayerPrefs.SetFloat("waiting", 0.17f);
                        PlayerPrefs.SetFloat("Speed", 0.17f);
                        PlayerPrefs.SetInt("Time_movement", 30);
                        break;
                    case 20:
                        PlayerPrefs.SetFloat("waiting", 0.15f);
                        PlayerPrefs.SetFloat("Speed", 0.15f);
                        PlayerPrefs.SetInt("Time_movement", 30);
                        break;
                    default:
                        PlayerPrefs.SetFloat("waiting", 0.15f);
                        PlayerPrefs.SetFloat("Speed", 0.15f);
                        PlayerPrefs.SetInt("Time_movement", 30);
                        break;
                }
            }

            Tap_Bet_manag_obj.GetComponent<Animator>().Play("StatusPanelDiaplay", -1, 0);
            gamestatus.text = "Congratulations !!  You Win " + BetAmount + " Coin.";

            yield return new WaitForSeconds(2f);

            obj.GetComponent<Animator>().Play("CupDownAnim", -1, 0);
            yield return new WaitForSeconds(3f);
            Tap_Bet_manag_obj.GetComponent<Animator>().Play("BetOptionDisplay", -1, 0);

            timer = 0;
            gameStatus = GameStatus.GameStart;
            setGAme_MOde();

            if (CurrentCup < ChangeWith_cup)
            {
                Cups_temp[ChangeWith_cup].GetComponent<Canvas>().sortingOrder = 6;
                Cups_temp[CurrentCup].GetComponent<Canvas>().sortingOrder = 2;
            }
            else
            {
                Cups_temp[CurrentCup].GetComponent<Canvas>().sortingOrder = 6;
                Cups_temp[ChangeWith_cup].GetComponent<Canvas>().sortingOrder = 2;
            }

            for (int i = 0; i < Cups_temp.Length; i++)
            {
                if (i != CurrentCup && i != ChangeWith_cup)
                {
                    Cups_temp[i].GetComponent<Canvas>().sortingOrder = 4;
                }
            }

            StartCoroutine(CupMovement());

            yield return null;
        }
        else
        {
            PlayerPrefs.SetInt("Coin", PlayerPrefs.GetInt("Coin", 500) - BetAmount);
            if (PlayerPrefs.GetInt("Coin", 500) > 0)
            {
                print("you loss");
                obj.GetComponent<Animator>().Play("CupUpAnim", -1, 0);
                yield return new WaitForSeconds(2f);

                coin.text = PlayerPrefs.GetInt("Coin", 500).ToString();

                Tap_Bet_manag_obj.GetComponent<Animator>().Play("StatusPanelDiaplay", -1, 0);
                gamestatus.text = "Opps !!  You Lose " + BetAmount + " Coin.";

                obj.GetComponent<Animator>().Play("CupDownAnim", -1, 0);
                yield return new WaitForSeconds(1.5f);
                Cups[1].GetComponent<Animator>().Play("CupUpAnim", -1, 0);
                yield return new WaitForSeconds(2f);
                Cups[1].GetComponent<Animator>().Play("CupDownAnim", -1, 0);
                yield return new WaitForSeconds(3f);

                Tap_Bet_manag_obj.GetComponent<Animator>().Play("BetOptionDisplay", -1, 0);
                timer = 0;
                gameStatus = GameStatus.GameStart;
                setGAme_MOde();

                if (CurrentCup < ChangeWith_cup)
                {
                    Cups_temp[ChangeWith_cup].GetComponent<Canvas>().sortingOrder = 6;
                    Cups_temp[CurrentCup].GetComponent<Canvas>().sortingOrder = 2;
                }
                else
                {
                    Cups_temp[CurrentCup].GetComponent<Canvas>().sortingOrder = 6;
                    Cups_temp[ChangeWith_cup].GetComponent<Canvas>().sortingOrder = 2;
                }

                for (int i = 0; i < Cups_temp.Length; i++)
                {
                    if (i != CurrentCup && i != ChangeWith_cup)
                    {
                        Cups_temp[i].GetComponent<Canvas>().sortingOrder = 4;
                    }
                }

                StartCoroutine(CupMovement());
            }
            else
            {
                Tap_Bet_manag_obj.SetActive(false);
                enoghttext.text = "Sorry, You don't have enough coin.";
                Play_again_btn.SetActive(true);
            }
            yield return null;
        }
    }
}
