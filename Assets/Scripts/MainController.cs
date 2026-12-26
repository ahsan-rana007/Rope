using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.EventSystems;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
public class MainController : MonoBehaviour
{
    RaycastHit Hit, frompresent;
    private Vector3 screenPoint;
    private Vector3 offset;
    public Vector3 liftoffpoint;
    public Material VailedPos;
    public Material InvailedPos;
    public List<GameObject> KeyOnPlus;
    public List<GameObject> pumppoints;
    public List<GameObject> Pads;
    public List<GameObject> Keys;
    public GameObject transparentkeys;
    public GameObject presentlift;
    public GameObject PumpEffect;
    public GameObject CashHolder;
    public GameObject Cash;
    public GameObject MoneyFlow;
    public GameObject placedcliked;
    public float PresentEarning;
    public float EarningSoFar;
    public TextMeshProUGUI PresentEarningText;
    public TextMeshProUGUI EarningSoFarText;
    public static MainController Instance;
    public Vector3 primaryclick;
    public Vector3 secondaryclick;
    private void Awake()
    {
        // ClearingData();
        if (!Instance)
        {
            Instance = this;
        }
        LoadKeypostion();
    }
    void Start()
    {
      //  PlayerPrefs.SetFloat("PE", 10000000);
        PresentEarningText.text = Stringformatting(PlayerPrefs.GetFloat("PE", 10));
        EarningSoFarText.text = Stringformatting(PlayerPrefs.GetFloat("SF", 10));
        StartCoroutine(ClickPlacedKeys());
        if(AdManager.instance)
        {
            AdManager.instance.loadrewardedAd();
        }
        StartCoroutine(CheckIfWecanProvideFreeButton());
        StartCoroutine(interads());
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            ClearingData();

        }
        if (Input.GetMouseButtonDown(0))
        {
            if (!EventSystem.current.currentSelectedGameObject)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out Hit, Mathf.Infinity))
                {
                    if (Hit.collider != null)
                    {
                        if (Hit.collider.CompareTag("key"))
                        {
                            GameObject temp = Hit.collider.gameObject;
                            presentlift = temp;
                            liftoffpoint = temp.transform.position;
                            if (KeyOnPlus.Contains(presentlift))
                            {
                                presentlift.GetComponent<key>().StopDG();
                                KeyOnPlus.Remove(presentlift);
                            }
                            temp.transform.position = new Vector3(temp.transform.position.x, temp.transform.position.y + 2.5f, temp.transform.position.z);
                            screenPoint = Camera.main.WorldToScreenPoint(temp.transform.position);

                            if (AudioManager.instance)
                            {
                                AudioManager.instance.Play("lift");
                            }
                        }
                        if (Hit.collider.CompareTag("placedkey"))
                        {
                            placedcliked = Hit.collider.gameObject;
                            primaryclick = new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);
                            playerclicked();
                        }
                    }
                }
            }
        }
        if (Input.GetMouseButton(0) && presentlift != null)
        {
            Vector3 cursorPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);
            Vector3 cursorPosition = Camera.main.ScreenToWorldPoint(cursorPoint) + offset;
            presentlift.transform.position = new Vector3(cursorPosition.x, presentlift.transform.position.y, cursorPosition.z);
            Physics.Raycast(presentlift.transform.position, Vector3.down * 10, out frompresent);
            Debug.DrawRay(presentlift.transform.position, Vector3.down * 10, Color.yellow);
            if (frompresent.collider != null)
            {
                if (presentlift.transform.position.z > -2.35f)
                {
                    if (presentlift.GetComponent<key>().checking())
                    {
                        presentlift.transform.GetChild(0).GetComponent<MeshRenderer>().material = MainController.Instance.VailedPos;
                    }
                    else
                    {
                        presentlift.transform.GetChild(0).GetComponent<MeshRenderer>().material = MainController.Instance.InvailedPos;
                    }
                    GameObject temppresent = presentlift.transform.GetChild(0).gameObject;
                    if (frompresent.collider.tag == "plug")
                    {
                        temppresent.transform.position = new Vector3(frompresent.transform.position.x, 0.86f, frompresent.transform.position.z);
                        temppresent.SetActive(true);
                    }
                    else
                    {
                        Vector3 temppos = frompresent.point;
                        temppos = new Vector3(temppos.x, 0.86f, temppos.z);
                        temppresent.transform.position = temppos;
                    }
                }

                else
                {
                    presentlift.transform.GetChild(0).gameObject.SetActive(false);
                }
            }
        }
        if (Input.GetMouseButton(0) && placedcliked != null)
        {
            Vector3 cursorPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);
            if (Vector3.Distance(primaryclick, cursorPoint) > 0.35f)
            {
                presentlift = placedcliked;
                liftoffpoint = placedcliked.transform.position;
                if (KeyOnPlus.Contains(presentlift))
                {
                    presentlift.GetComponent<key>().StopDG();
                    KeyOnPlus.Remove(presentlift);
                }
                presentlift.transform.position = new Vector3(presentlift.transform.position.x, presentlift.transform.position.y + 2.5f, presentlift.transform.position.z);
                screenPoint = Camera.main.WorldToScreenPoint(presentlift.transform.position);
                placedcliked = null;
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            if (presentlift != null)
            {
                if (presentlift.transform.position.z < -2.35f)
                {
                    Physics.Raycast(presentlift.transform.position, Vector3.down * 10, out frompresent);
                    Debug.DrawRay(presentlift.transform.position, Vector3.down * 10, Color.yellow);
                    if (frompresent.collider.CompareTag("Fullrack"))
                    {
                        GameObject hittingkey = frompresent.collider.transform.GetComponent<Emptyracks>().KeyPresentHolding;
                        if (hittingkey != presentlift)
                        {
                            Mergeplaceing(hittingkey, presentlift);
                        }
                        else
                        {
                            BackPos();
                        }
                    }
                    else if (frompresent.collider.CompareTag("key"))
                    {
                        if (frompresent.collider.gameObject != presentlift)
                        {
                            Mergeplaceing(frompresent.collider.gameObject, presentlift);
                        }
                    }
                    else if (frompresent.collider.CompareTag("Emptyrack"))
                    {
                        GameObject Temp = frompresent.collider.gameObject;
                        presentlift.transform.position = new Vector3(Temp.transform.position.x, 0.86f, Temp.transform.position.z);
                        frompresent.collider.GetComponent<Emptyracks>().KeyPresentHolding = presentlift;
                        presentlift.tag = "key";
                        presentlift = null;
                        placedcliked = null;
                        MainController.Instance.emptyrackchecking();
                        GameData.Instance.UpdatePosition();
                    }
                    else
                    {
                        BackPos();
                    }
                }
                else
                {
                    Physics.Raycast(presentlift.transform.position, Vector3.down * 5, out frompresent);
                    if (frompresent.collider != null && frompresent.collider.tag == "plug")
                    {
                        if (presentlift.GetComponent<key>().checking())
                        {
                            GameObject temp = frompresent.collider.gameObject;
                            presentlift.transform.tag = "placedkey";
                            presentlift.transform.position = new Vector3(temp.transform.position.x, 0.86f, temp.transform.position.z);
                            presentlift.transform.GetChild(0).gameObject.SetActive(false);
                            if (!KeyOnPlus.Contains(presentlift))
                            {
                                KeyOnPlus.Add(presentlift);
                            }
                            presentlift = null;
                            placedcliked = null;
                            MainController.Instance.emptyrackchecking();
                            GameData.Instance.UpdatePosition();
                            if (AudioManager.instance)
                            {
                                AudioManager.instance.Play("placed");
                            }
                        }
                        else
                        {
                            BackPos();
                        }
                    }
                    else
                    {
                        BackPos();
                    }
                    presentlift = null;
                }
            }
            presentlift = null;
            placedcliked = null;
        }
    }
    public void click()
    {
        if (KeyOnPlus.Count > 0)
        {
            float PumpMoney = 0;
            for (int i = 0; i < KeyOnPlus.Count; i++)
            {
                KeyOnPlus[i].GetComponent<key>().ClickMovement();
                float a = KeyOnPlus[i].GetComponent<key>().NumberOfThisKey;
                a = a + (a * PlayerPrefs.GetFloat("IncomePower", 0.1f));
                PumpMoney += a;
            }
            if (AudioManager.instance)
            {
                AudioManager.instance.Play("Clicked");
            }
            GameObject temp = Instantiate(PumpEffect, pumppoints[0].transform.position, Quaternion.identity);
            Pump pump = temp.GetComponent<Pump>();
            pump.pointstofollow = pumppoints;
            pump.MoneyToBeAdded = PumpMoney;
            pump.Follow();
        }
    }
    public void BackPos()
    {
        // Debug.Log("To Back Pos");
        if (AudioManager.instance)
        {
            AudioManager.instance.Play("placed");
        }
        if (liftoffpoint.z > -2.35f)
        {
            if (!KeyOnPlus.Contains(presentlift))
            {
                KeyOnPlus.Add(presentlift);
            }
        }
        presentlift.transform.position = liftoffpoint;
        presentlift = null;
        placedcliked = null;
    }
    public void playerclicked()
    {
        click();
    }
    public void ClearingData()
    {
        Debug.Log("cleared");
        string path = Application.persistentDataPath + "/keypostion.save";
        if (File.Exists(path))
        {
            BinaryFormatter binaryFormatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);
            List<SaveData> Gd = binaryFormatter.Deserialize(stream) as List<SaveData>;
            Gd.Clear();
            stream.Close();
            stream = new FileStream(path, FileMode.Create);
            binaryFormatter.Serialize(stream, Gd);
            stream.Close();
        }
    }
    public void LoadKeypostion()
    {
        string path = Application.persistentDataPath + "/keypostion.save";
        if (File.Exists(path))
        {
            BinaryFormatter binaryFormatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);
            List<SaveData> Gd = binaryFormatter.Deserialize(stream) as List<SaveData>;
            GameData.Instance.saveddata = Gd;
            for (int i = 0; i < Gd.Count; i++)
            {
                GameObject mergeresults = null;
                Vector3 temppos = new Vector3(Gd[i].KeyPostionX, Gd[i].KeyPostionY, Gd[i].KeyPostionZ);
                int temp = Gd[i].Key;

                switch (temp)
                {

                    case 1:
                        mergeresults = Keys[0];
                        break;
                    case 2:
                        mergeresults = Keys[1];
                        break;
                    case 4:
                        mergeresults = Keys[2];
                        break;
                    case 8:
                        mergeresults = Keys[3];
                        break;
                    case 16:
                        mergeresults = Keys[4];
                        break;
                    case 32:
                        mergeresults = Keys[5];
                        break;
                    case 64:
                        mergeresults = Keys[6];
                        break;
                    case 128:
                        mergeresults = Keys[7];
                        break;
                    case 256:
                        mergeresults = Keys[8];
                        break;
                    case 512:
                        mergeresults = Keys[9];
                        break;
                    case 1024:
                        mergeresults = Keys[10];
                        break;
                    default:
                        Debug.Log("ok");
                        break;
                }
                GameObject tempgame = Instantiate(mergeresults, temppos, mergeresults.transform.rotation);
                if (Gd[i].Tag == "placedkey")
                {
                    KeyOnPlus.Add(tempgame);
                }
                tempgame.tag = Gd[i].Tag;
            }
            emptyrackchecking();
            stream.Close();
        }
        else
        {
            Debug.LogError("Save file not found in " + path);
        }
    }
    public void SaveKeylocations()
    {
        BinaryFormatter binaryFormatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/keypostion.save";
        FileStream stream = new FileStream(path, FileMode.Create);
        List<SaveData> Sd = GameData.Instance.saveddata;
        binaryFormatter.Serialize(stream, Sd);
        stream.Close();
    }
    public void emptyrackchecking()
    {
        for (int i = 0; i < Pads.Count; i++)
        {
            Pads[i].GetComponent<Emptyracks>().CheckWhatIHave();
        }
      
    }                                             
    public IEnumerator ClickPlacedKeys()
    {
        yield return new WaitForSeconds(1f);
        click();
        StartCoroutine(ClickPlacedKeys());
    }
    public string Stringformatting(float amount)
    {
        float a = amount;
        if (a > 100000000)
        {
            string b = "$" + string.Format("{0:#.##}", (float)a / 1000000) + "M";
            return b;
        }
        else if (a > 10000000)
        {
            string b = "$" + string.Format("{0:#.##}", (float)a / 1000000) + "M";
            return b;

        }
        else if (a > 1000000)
        {
            string b = "$" + string.Format("{0:#.##}", (float)a / 1000000) + "M";
            return b;
        }
        else if (a > 100000)
        {
            string b = "$" + string.Format("{00:#.##}", (float)a / 1000) + "K";
            return b;

        }
        else if (a > 10000)
        {
            string b = "$" + string.Format("{00:#.##}", (float)a / 1000) + "K";
            return b;
        }
        else if (a > 1000)
        {
            string b = "$" + string.Format("{00:#.##}", (float)a / 1000) + "K";
            return b;
        }
        else
        {
            string b = "$" + string.Format("{00:#.##}", (float)a);
            return b;
        }

    }
    public IEnumerator CheckIfWecanProvideFreeButton()
    {
        yield return new WaitForSeconds(3f);
        for (int i = 0; i < Pads.Count; i++)
        {
            if (Pads[i].GetComponent<Emptyracks>().KeyPresentHolding == null)
            {
                Buttons.instance.FreeButtonOn();
                break;
            }
            else
            {
                Buttons.instance.DisableFreeButton();
            }
        }
        StartCoroutine(CheckIfWecanProvideFreeButton());
    }
    public void AddMoneyThisManyTimes(float MoneyToAdd)
    {
        for (int i = 0; i < 2; i++)
        {
            GameObject temp = Instantiate(Cash, CashHolder.transform.position, Cash.transform.rotation);
            temp.transform.parent = CashHolder.transform;
        }
        PlayerPrefs.SetFloat("PE", PlayerPrefs.GetFloat("PE", 10) + MoneyToAdd);
        PresentEarningText.text = Stringformatting(PlayerPrefs.GetFloat("PE", 100));
        PlayerPrefs.SetFloat("SF", PlayerPrefs.GetFloat("SF", 10) + MoneyToAdd);
        EarningSoFarText.text = Stringformatting(PlayerPrefs.GetFloat("SF", 100));
        if (CashHolder.transform.childCount >= 185)
        {
            int j = CashHolder.transform.childCount;
            for (int i = 0; i < j; i++)
            {
                Destroy(CashHolder.transform.GetChild(i).transform.gameObject);
            }
        }
        Buttons.instance.unableanddisablebutton();
    }
    public void Flowmoney(GameObject buttonPos, string amount)
    {
        Vector3 temp = buttonPos.transform.position;
        temp = new Vector3(buttonPos.transform.position.x, buttonPos.transform.position.y + 0.25f, buttonPos.transform.position.z);
        GameObject newflow = Instantiate(MoneyFlow, temp, MoneyFlow.transform.rotation);
        float a = int.Parse(amount);
        a = a + (a * PlayerPrefs.GetFloat("IncomePower", 0.1f));
        newflow.GetComponentInChildren<TextMeshProUGUI>().text = "$" + a.ToString();
        newflow.transform.DOMoveY(2f, 0.5f).OnComplete(() =>
        {
            Destroy(newflow);
        });
    }
    public void Mergeplaceing(GameObject hittingrack, GameObject presentlift)
    {
        if (hittingrack.GetComponent<key>().NumberOfThisKey == presentlift.GetComponent<key>().NumberOfThisKey)
        {
            bool merge = true;
            int presentnumber = hittingrack.GetComponent<key>().NumberOfThisKey;
            GameObject mergeresults = null;
            switch (presentnumber)
            {
                case 1:
                    mergeresults = Keys[1];
                    break;
                case 2:
                    mergeresults = Keys[2];
                    break;
                case 4:
                    mergeresults = Keys[3];
                    break;
                case 8:
                    mergeresults = Keys[4];
                    break;
                case 16:
                    mergeresults = Keys[5];
                    break;
                case 32:
                    mergeresults = Keys[6];
                    break;
                case 64:
                    mergeresults = Keys[7];
                    break;
                case 128:
                    mergeresults = Keys[8];
                    break;
                case 256:
                    mergeresults = Keys[9];
                    break;
                case 512:
                    mergeresults = Keys[10];
                    break;
                case 1024:
                    merge = false;
                    break;

            }
            if (merge)
            {
                GameObject Temp = hittingrack;
                Vector3 temp = new Vector3(Temp.transform.position.x, 0.77f, Temp.transform.position.z);
                Instantiate(mergeresults, temp, mergeresults.transform.rotation);
                if (GameData.Instance.KeyInGame.Contains(hittingrack))
                {
                    GameData.Instance.KeyInGame.Remove(hittingrack);
                }
                if (GameData.Instance.KeyInGame.Contains(presentlift))
                {
                    GameData.Instance.KeyInGame.Remove(presentlift);
                }
                Destroy(hittingrack);
                Destroy(presentlift);
                GameData.Instance.AddInAKey();
                emptyrackchecking();
                placedcliked = null;
                if (AudioManager.instance)
                {
                    AudioManager.instance.Play("placed");
                }
                SaveKeylocations();
            }
            else
            {
                BackPos();
            }
        }
        else
        {
            BackPos();
        }
    }

    public IEnumerator interads()
    {
        if (AdManager.instance)
        {
            AdManager.instance.loadInterstitial();
        }
        Debug.Log("showing aads");
        yield return new WaitForSeconds(60);
        if(AdManager.instance)
        {
            AdManager.instance.showInterstitial();
        }
        StartCoroutine(interads());
      
    }

}

