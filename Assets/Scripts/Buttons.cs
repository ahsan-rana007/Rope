using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
public class Buttons : MonoBehaviour
{
    public List<GameObject> Emptyrack;
    public GameObject PlusOneKey;
    public GameObject CashToButton;
    public float CashNeedForNewButton;
    public GameObject ButtonForCash;
    public Sprite UnableButtonForCashButton;
    public Sprite DisableButton;
    public GameObject UpdatePanel;
    public GameObject LowerPanel;
    public GameObject FreeButton;
    public GameObject FreeButtonLoading;
    public GameObject FreeButtonPlay;
    public bool FreeButtonAvailed;
    public static Buttons instance;
    private void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
    }
    public void Start()
    {
        CashToButton.GetComponentInChildren<TextMeshProUGUI>().text = MainController.Instance.Stringformatting(GetCash());
        UpdatePanel.SetActive(false);
        FreeButtonAvailed = false;
        DisableFreeButton();
    }
    public void PlaceAOneKey()
    {
        for (int i = 0; i < Emptyrack.Count; i++)
        {
            if (Emptyrack[i].transform.tag == "Emptyrack")
            {
                if (PlayerPrefs.GetFloat("PE", 10) >= GetCash())
                {
                    {
                        PlayerPrefs.SetFloat("PE", PlayerPrefs.GetFloat("PE", 10) - GetCash());
                        MainController.Instance.PresentEarningText.text = MainController.Instance.Stringformatting(PlayerPrefs.GetFloat("PE", 100));
                        float temp = PlayerPrefs.GetFloat("CashNeedForNewButton", 1);
                        temp++;
                        float a = 5 * (temp * temp);
                        CashToButton.GetComponentInChildren<TextMeshProUGUI>().text = MainController.Instance.Stringformatting(a);
                        PlayerPrefs.SetFloat("CashNeedForNewButton", temp);
                    }
                    GameObject Temp = Emptyrack[i].transform.gameObject;
                    Vector3 location = new Vector3(Temp.transform.position.x, Temp.transform.position.y + 0.35f, Temp.transform.position.z);
                    GameObject placedkey = Instantiate(PlusOneKey, location, Quaternion.identity);
                    Emptyrack[i].GetComponent<Emptyracks>().KeyPresentHolding = placedkey;
                    MainController.Instance.emptyrackchecking();
                    MainController.Instance.SaveKeylocations();
                    if (AudioManager.instance)
                    {
                        AudioManager.instance.Play("placed");
                    }
                    break;
                }

            }
        }
    }
    public void GiveAButton()
    {
        for (int i = 0; i < Emptyrack.Count; i++)
        {
            if (Emptyrack[i].transform.tag == "Emptyrack")
            {
                    GameObject Temp = Emptyrack[i].transform.gameObject;
                    Vector3 location = new Vector3(Temp.transform.position.x, Temp.transform.position.y + 0.35f, Temp.transform.position.z);
                    GameObject placedkey = Instantiate(PlusOneKey, location, Quaternion.identity);
                    Emptyrack[i].GetComponent<Emptyracks>().KeyPresentHolding = placedkey;
                    MainController.Instance.emptyrackchecking();
                    MainController.Instance.SaveKeylocations();
                    if (AudioManager.instance)
                    {
                        AudioManager.instance.Play("placed");
                    }
                    break;
               

            }
        }
    }
    public float GetCash()
    {
        float temp = PlayerPrefs.GetFloat("CashNeedForNewButton", 1);
        float a = 5 * (temp * temp);
        return a;
    }
    public void unableanddisablebutton()
    {
        if (PlayerPrefs.GetFloat("PE", 10) >= GetCash())
        {
            ButtonForCash.GetComponent<Image>().sprite = UnableButtonForCashButton;
        }
        else
        {
            ButtonForCash.GetComponent<Image>().sprite = DisableButton;
        }
    }
    public void PowerUpClick()
    {
        UpdatePanel.SetActive(true);
        UpdatePanel.GetComponentInChildren<UpdatePower>().CheckifClickingpossible();
        LowerPanel.SetActive(false);
    }
    public void closeUpgrade()
    {
        UpdatePanel.SetActive(false);
        LowerPanel.SetActive(true);
    }
    public void FreeButtonOn()
    {
        if (AdManager.instance)
        {
            if (AdManager.instance.rewardedAd != null)
            {
                if (AdManager.instance.rewardedAd.IsLoaded())
                {
                    EnableFreeButton();
                }
                else
                {
                    if(!AdManager.instance.rewardedAd.IsLoaded())
                    {
                        AdManager.instance.loadrewardedAd();
                    }
                    DisableFreeButton();
                }
            }
            else
            {
                AdManager.instance.loadrewardedAd();
            }
        }
    }
    public void EnableFreeButton()
    {
        FreeButtonLoading.transform.gameObject.SetActive(false);
        FreeButtonPlay.transform.gameObject.SetActive(true);
        FreeButtonAvailed = true;
    }
    public void DisableFreeButton()
    {
        FreeButtonLoading.transform.gameObject.SetActive(true);
        FreeButtonPlay.transform.gameObject.SetActive(false);
        FreeButtonAvailed = false;
    }
    public void GiveAFreeButton()
    {
        if (FreeButtonAvailed)
        {
            if (AdManager.instance)
            {
                AdManager.instance.showRewardVideo();
            }
        }
    }
}

