using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class UpdatePower : MonoBehaviour
{
    public TextMeshProUGUI IncomePower1;
    public TextMeshProUGUI IncomePower2;
    public TextMeshProUGUI IncomePowerMoneyneed;

    public GameObject IncomeEnable;
    [Space(10)]
    public TextMeshProUGUI ButtonSpeedPower1;
    public TextMeshProUGUI ButtonSpeedPower2;
    public TextMeshProUGUI ButtonSpeedPowerMoneyneed;

    public GameObject ButtonEnable;
    [Space(10)]
    public TextMeshProUGUI OfflinePower1;
    public TextMeshProUGUI OfflinePower2;
    public TextMeshProUGUI OfflinePowerMoneyneed;
    public float temp = 0;
    public float a = 0;
    [Space(10)]
    public Color IncomeColor;
    public Color ButtonSpeedColor;
    public Color DisableColor;
    void Start()
    {
        DisplayIncomePowerChange();
        DisplayButtonSpeedChange();
      //  DisplayOfflinePowerChange();
        CheckifClickingpossible();
    }
    public void IncreaseIncomePower()
    {
        if (UpdatePowers("IncomePowerMoneyneed") <= GetCash())
        {
            IncomePowerMoneyneed.text = Upgradethis("IncomePowerMoneyneed", "IncomePower");
            DisplayIncomePowerChange();
        }
    }
    public void IncreaseButtonSpeedPower()
    {
        if (UpdatePowers("ButtonSpeedPowerMoneyneed") <= GetCash())
        {
            ButtonSpeedPowerMoneyneed.text = Upgradethis("ButtonSpeedPowerMoneyneed", "ButtonSpeedPower");
            DisplayButtonSpeedChange();
        }
    }
    public void IncreaseOfflinePower()
    {
        if (UpdatePowers("OfflinePowerMoneyneed") <= GetCash())
        {
            OfflinePowerMoneyneed.text = Upgradethis("OfflinePowerMoneyneed", "OfflinePower");
            DisplayOfflinePowerChange();
        }
    }
    public void DisplayIncomePowerChange()
    {
        float a = PlayerPrefs.GetFloat("IncomePower", 0.1f);
        IncomePower1.text = "+" + stringformattingforpower(a);
        IncomePower2.text = "+" + stringformattingforpower(a + 0.1f);
        {
            temp = PlayerPrefs.GetFloat("IncomePowerMoneyneed", 1);
            a = 30 * (temp * temp);
            IncomePowerMoneyneed.text = MainController.Instance.Stringformatting(a);
        }
    }
    public void DisplayButtonSpeedChange()
    {
        ButtonSpeedPower1.text = "+" + stringformattingforpower(PlayerPrefs.GetFloat("ButtonSpeedPower", 0.1f));
        ButtonSpeedPower2.text = "+" + stringformattingforpower(PlayerPrefs.GetFloat("ButtonSpeedPower", 0.1f) + 0.1f);
        {
            temp = PlayerPrefs.GetFloat("ButtonSpeedPowerMoneyneed", 1);
            a = 30 * (temp * temp);
            ButtonSpeedPowerMoneyneed.text = MainController.Instance.Stringformatting(a);
        }
    }
    public void DisplayOfflinePowerChange()
    {
        OfflinePower1.text = "+" + stringformattingforpower(PlayerPrefs.GetFloat("OfflinePower", 0.1f));
        OfflinePower2.text = "+" + stringformattingforpower(PlayerPrefs.GetFloat("OfflinePower", 0.1f) + 0.1f);
        {
            temp = PlayerPrefs.GetFloat("OfflinePowerMoneyneed", 1);
            a = 30 * (temp * temp);
            OfflinePowerMoneyneed.text = MainController.Instance.Stringformatting(a);
        }
    }
    public string stringformattingforpower(float a)
    {
        string b = string.Format("{0:##.#}", a);
        return b;
    }
    public float UpdatePowers(string PowerNumber)
    {
        float temp = PlayerPrefs.GetFloat(PowerNumber, 1);
        float a = 30 * (temp * temp);
        return a;
    }
    public float GetCash()
    {
        float temp = PlayerPrefs.GetFloat("PE", 10);
        return temp;
    }
    public void Displaypresenttext()
    {
        MainController.Instance.PresentEarningText.text = MainController.Instance.Stringformatting(PlayerPrefs.GetFloat("PE", 100));
    }
    public string Upgradethis(string Temp,string WhichPower)
    {
        PlayerPrefs.SetFloat(WhichPower, PlayerPrefs.GetFloat(WhichPower, 0.1f) + 0.1f);
        PlayerPrefs.SetFloat("PE", GetCash() - UpdatePowers(Temp));
        float Thispower = PlayerPrefs.GetFloat(Temp, 1);
        Thispower++;
        float a = 30 * (Thispower * Thispower);
        PlayerPrefs.SetFloat(Temp, Thispower);
        Displaypresenttext();
        CheckifClickingpossible();
        return MainController.Instance.Stringformatting(a);
    }

    public void CheckifClickingpossible()
    {
        if (UpdatePowers("IncomePowerMoneyneed") >= GetCash())
        {
            IncomeEnable.GetComponent<Image>().color = DisableColor;
        }
        else
        {
            IncomeEnable.GetComponent<Image>().color = IncomeColor;

        }
        if (UpdatePowers("ButtonSpeedPowerMoneyneed") >= GetCash())
        {
            ButtonEnable.GetComponent<Image>().color = DisableColor;
        }
        else
        {
            ButtonEnable.GetComponent<Image>().color = IncomeColor;

        }
    }
}
