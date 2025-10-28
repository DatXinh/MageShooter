using UnityEngine;
using System.Collections;
using TMPro;
using DG.Tweening;

public class SpawnerManager : MonoBehaviour
{
    [Header("Prefabs & Object References")]
    public GameObject playerPrefab;
    public GameObject bossPrefab;
    public GameObject Barrie1;
    public GameObject Barrie2;

    [Header("Spawn Positions")]
    public Transform playerPos1;
    public Transform playerPos2;
    public Transform bossPos1;
    public Transform bossPos2;

    [Header("UI")]
    public TMP_Text StartText;

    private PlayerController playerController;
    private PlayerFocus playerFocus;
    private MonoBehaviour[] allScriptsBoss;

    private GameObject player;
    private GameObject boss;

    void Start()
    {
        Barrie1.SetActive(false);
        Barrie2.SetActive(false);

        // Sinh player và boss
        player = Instantiate(playerPrefab, playerPos1.position, Quaternion.identity);
        boss = Instantiate(bossPrefab, bossPos1.position, Quaternion.identity);

        // Lấy script để disable
        playerController = player.GetComponent<PlayerController>();
        playerFocus = player.GetComponent<PlayerFocus>();
        allScriptsBoss = boss.GetComponentsInChildren<MonoBehaviour>(true);

        // Disable tất cả khi bắt đầu
        foreach (MonoBehaviour script in allScriptsBoss)
            script.enabled = false;
        playerController.enabled = false;
        playerFocus.enabled = false;

        // Bắt đầu chuỗi đếm ngược
        StartCoroutine(CountdownSequence());
    }

    IEnumerator CountdownSequence()
    {
        // -------------------------
        // 3️⃣ Giây đầu: Player vào vị trí
        // -------------------------
        yield return StartCoroutine(ShowCountdownNumber("3"));
        yield return StartCoroutine(MoveOverSeconds(player, playerPos2.position, 1f));

        // -------------------------
        // 2️⃣ Giây tiếp: Boss vào vị trí
        // -------------------------
        yield return StartCoroutine(ShowCountdownNumber("2"));
        yield return StartCoroutine(MoveOverSeconds(boss, bossPos2.position, 1f));

        // -------------------------
        // 1️⃣ Giây kế: Bật tường chắn
        // -------------------------
        yield return StartCoroutine(ShowCountdownNumber("1"));
        Barrie1.SetActive(true);
        Barrie2.SetActive(true);
        yield return new WaitForSeconds(1f);

        // -------------------------
        // 🔥 FIGHT!
        // -------------------------
        yield return StartCoroutine(ShowCountdownNumber("FIGHT!"));

        // Bật tất cả script
        foreach (MonoBehaviour script in allScriptsBoss)
            script.enabled = true;
        playerController.enabled = true;
        playerFocus.enabled = true;

        yield return new WaitForSeconds(0.5f);
        StartText.text = "";
    }

    // -------------------------
    // Hiệu ứng hiển thị text đếm ngược
    // -------------------------
    IEnumerator ShowCountdownNumber(string text)
    {
        StartText.text = text;
        StartText.alpha = 0f;
        StartText.transform.localScale = Vector3.one * 0.5f;

        // Fade in + scale to full
        StartText.DOFade(1f, 0.3f);
        StartText.transform.DOScale(1.2f, 0.3f).SetEase(Ease.OutBack);

        yield return new WaitForSeconds(0.7f);

        // Fade out + scale nhỏ lại
        StartText.DOFade(0f, 0.3f);
        StartText.transform.DOScale(0.5f, 0.3f).SetEase(Ease.InBack);

        yield return new WaitForSeconds(0.3f);
    }

    // -------------------------
    // Di chuyển mượt trong thời gian xác định
    // -------------------------
    IEnumerator MoveOverSeconds(GameObject obj, Vector3 end, float seconds)
    {
        float elapsedTime = 0;
        Vector3 startPos = obj.transform.position;

        while (elapsedTime < seconds)
        {
            obj.transform.position = Vector3.Lerp(startPos, end, elapsedTime / seconds);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        obj.transform.position = end;
    }
}
