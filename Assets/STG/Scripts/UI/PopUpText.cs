using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.STG.Game;
using Unity.STG.Utiles;

public class PopUpText : MonoBehaviour
{
    [SerializeField] float floatSpeed = 2f; // テキストの移動速度
    [SerializeField] float fadeDuration = 1f; // フェードアウト時間
    [SerializeField] Vector3 correctPosition = new Vector3(0, 0.3f, 0);
    [SerializeField] MinMaxVector3 randomPosition = new MinMaxVector3();

    TextMeshProUGUI textComp = null;
    Actor m_Actor = null;
    public string id = "";

    private void Awake()
    {
        m_Actor = GetComponent<Actor>();
        textComp = GetComponentInChildren<TextMeshProUGUI>();
    }

    public void SetText(string text, Color color)
    {
        if (!textComp) return;

        textComp.text = text;
        textComp.color = color;
    }

    public IEnumerator FadeAndMoveUp()
    {
        float elapsedTime = 0f;
        Vector3 startPos = transform.position + randomPosition.GetValueFromRatio(Random.Range(0.0f,1.0f));

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            // 上に移動
            transform.position = startPos + correctPosition + Vector3.up * floatSpeed * (elapsedTime / fadeDuration);

            // フェードアウト
            float alpha = Mathf.Lerp(1, 0, elapsedTime / fadeDuration);
            textComp.color = new Color(textComp.color.r, textComp.color.g, textComp.color.b, alpha);

            yield return null;
        }

        if (!m_Actor) Destroy(this.gameObject);

        m_Actor.OnRelease(id);
    }
}
