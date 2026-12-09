using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    private static readonly Color NormalColor = Color.white;
    private static readonly Color CriticalColor = new Color(1f, 0.82f, 0.12f, 1f); // Vàng cam Brotato

    private TextMeshPro textMesh;
    private Vector3 velocity;
    private float lifetime = 0.65f;
    private float elapsed;
    private Vector3 targetScale;
    private Color baseColor;

    public static void Create(Vector3 worldPosition, float damageAmount, bool isCritical)
    {
        GameObject popupObj = new GameObject("DamagePopup");
        popupObj.transform.position = worldPosition + new Vector3(
            Random.Range(-0.25f, 0.25f),
            0.35f,
            0f
        );

        DamagePopup popup = popupObj.AddComponent<DamagePopup>();
        popup.Setup(damageAmount, isCritical);
    }

    private void Setup(float damageAmount, bool isCritical)
    {
        textMesh = gameObject.AddComponent<TextMeshPro>();
        textMesh.alignment = TextAlignmentOptions.Center;
        textMesh.textWrappingMode = TextWrappingModes.NoWrap;
        textMesh.sortingOrder = 200;

        int displayValue = Mathf.Max(1, Mathf.RoundToInt(damageAmount));

        if (isCritical)
        {
            textMesh.text = displayValue + "!";
            textMesh.fontSize = 4.6f;
            textMesh.fontStyle = FontStyles.Bold;
            baseColor = CriticalColor;
            targetScale = Vector3.one * 1.25f;
            lifetime = 0.75f;
        }
        else
        {
            textMesh.text = displayValue.ToString();
            textMesh.fontSize = 3.5f;
            textMesh.fontStyle = FontStyles.Bold;
            baseColor = NormalColor;
            targetScale = Vector3.one;
            lifetime = 0.6f;
        }

        textMesh.color = baseColor;

        // Viền đen giúp số đọc rõ trên mọi nền map
        textMesh.outlineWidth = 0.22f;
        textMesh.outlineColor = new Color32(0, 0, 0, 235);

        transform.localScale = targetScale * 0.6f;

        // Nảy lên theo hình vòng cung nhẹ
        velocity = new Vector3(
            Random.Range(-0.6f, 0.6f),
            isCritical ? 2.4f : 1.9f,
            0f
        );
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / lifetime);

        // Di chuyển chậm dần theo thời gian
        transform.position += velocity * Time.deltaTime;
        velocity = Vector3.Lerp(velocity, new Vector3(velocity.x * 0.5f, 0.3f, 0f), Time.deltaTime * 5f);

        // Hiệu ứng nảy to lúc mới xuất hiện (pop-in)
        if (t < 0.2f)
        {
            float popT = t / 0.2f;
            transform.localScale = Vector3.Lerp(targetScale * 0.6f, targetScale * 1.15f, popT);
        }
        else
        {
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * 10f);
        }

        // Mờ dần ở 40% cuối vòng đời
        if (t > 0.6f)
        {
            float fadeT = (t - 0.6f) / 0.4f;
            Color c = baseColor;
            c.a = Mathf.Lerp(1f, 0f, fadeT);
            textMesh.color = c;
        }

        if (elapsed >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}