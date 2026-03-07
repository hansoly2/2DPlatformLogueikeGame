using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    Transform canvasTrans;
    TextMeshProUGUI gemText;
    TextMeshProUGUI moneyText;
    TextMeshProUGUI enemyText;
    TextMeshProUGUI hpText;
    Slider hpSlider;
    
    public Image skill1Cover; // 1번 스킬 쿨타임 커버
    public Image skill2Cover; // 2번 스킬 쿨타임 커버

    Transform tr;

    TextMeshProUGUI GemText
    {
        get
        {
            if (gemText == null)
            {
                tr = MyUtility.FindChildRecursive(canvasTrans, "GemText");
                if (tr != null)
                {
                    gemText = tr.GetComponent<TextMeshProUGUI>();
                }
            }
            return gemText;
        }
    }

    TextMeshProUGUI MoneyText
    {
        get
        {
            if (moneyText == null)
            {
                tr = MyUtility.FindChildRecursive(canvasTrans, "MoneyText");
                if (tr != null)
                {
                    moneyText = tr.GetComponent<TextMeshProUGUI>();
                }
            }
            return moneyText;
        }
    }

    TextMeshProUGUI EnemyText
    {
        get
        {
            if (enemyText == null)
            {
                // 혹시 canvasTrans가 없으면 다시 찾기!
                if (canvasTrans == null) 
                    canvasTrans = GameObject.Find("Canvas")?.transform;

                if (canvasTrans != null)
                {
                    tr = MyUtility.FindChildRecursive(canvasTrans, "EnemyText");
                    if (tr != null) enemyText = tr.GetComponent<TextMeshProUGUI>();
                }
            }
            return enemyText;
        }
    }
    
    Slider HPSlider
    {
        get
        {
            if (hpSlider == null)
            {
                tr = MyUtility.FindChildRecursive(canvasTrans, "HP"); // 이름 꼭 맞춰야 해!
                if (tr != null)
                {
                    hpSlider = tr.GetComponent<Slider>();
                }
            }
            return hpSlider;
        }
    }

    TextMeshProUGUI HpText
    {
        get
        {
            if (hpText == null)
            {
                tr = MyUtility.FindChildRecursive(canvasTrans, "HPText");
                if (tr != null)
                {
                    hpText = tr.GetComponent<TextMeshProUGUI>();
                }
            }
            return hpText;
        }
    }

    private void Awake()
    {
        GameObject obj = GameObject.Find("Canvas");
        if (obj != null)
        {
            canvasTrans = obj.GetComponent<Transform>();
        }
        else
        {
            Debug.LogError("Canvas not found!");
        }
    }

    private void OnEnable()
    {
        ResourseManager.OnChangeGem += UpdateGemText;
        ResourseManager.OnChangeMoney += UpdateMoneyText;
        Player.OnChangeHP += UpdateHPBar;
    }

    private void OnDisable()
    {
        ResourseManager.OnChangeGem -= UpdateGemText;
        ResourseManager.OnChangeMoney -= UpdateMoneyText;
        Player.OnChangeHP -= UpdateHPBar;
    }

    private void UpdateMoneyText(int score)
    {
        MoneyText.text = Mathf.FloorToInt(score).ToString();
    }

    private void UpdateGemText(int score)
    {
        GemText.text = Mathf.FloorToInt(score).ToString();
    }

    public void UpdateEnemyText(int score)
    {
        if (EnemyText != null) 
        {
            EnemyText.text = score.ToString(); // Mathf.FloorToInt 필요 없으면 제거
        }
    }
    
    // 체력바 갱신 함수
    private void UpdateHPBar(float currentHP)
    {
        Debug.Log("UIManager.UpdateHPBar");
        float maxHP = Player.Instance.MaxHP;
        if (HPSlider != null &&  HpText != null)
        {
            // (현재체력 / 최대체력) 비율로 슬라이더 조절
            HPSlider.value = currentHP / Player.Instance.MaxHP;
            HpText.text = $"{Mathf.FloorToInt(currentHP)} / {Mathf.FloorToInt(maxHP)}";
        }
    }
    
    public void StartCooldown(int skillNum, float coolTime)
    {
        if (skillNum == 1) StartCoroutine(CooldownRoutine(skill1Cover, coolTime));
        else if (skillNum == 2) StartCoroutine(CooldownRoutine(skill2Cover, coolTime));
    }
    
    IEnumerator CooldownRoutine(Image cover, float time)
    {
        cover.fillAmount = 1; // 꽉 채우고 시작
        float current = 0;

        while (current < time)
        {
            current += Time.deltaTime;
            // 남은 시간 비율만큼 줄어듦 (1 -> 0)
            cover.fillAmount = 1 - (current / time); 
            yield return null;
        }

        cover.fillAmount = 0; // 끝!
    }
}
