using UnityEngine;
using DG.Tweening;

public class MenuTransition_DOTween : MonoBehaviour
{
    public RectTransform mainMenu;
    public RectTransform leversMenu;
    public RectTransform creditMenu;
    public RectTransform tutorialMenu;

    public float duration = 1f;
    public float screenWidth = 1920f;
    public float screenHeight = 1080f;
    public Ease easeType = Ease.OutSine;

    private bool isTransitioning = false;

    public void OnStartButton()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        // Đảm bảo next menu bắt đầu ngoài bên phải
        leversMenu.anchoredPosition = new Vector2(screenWidth, 0);

        // Tạo hai tween chạy song song
        Sequence seq = DOTween.Sequence();
        seq.Join(mainMenu.DOAnchorPosX(-screenWidth, duration).SetEase(easeType));
        seq.Join(leversMenu.DOAnchorPosX(0, duration).SetEase(easeType));

        seq.OnComplete(() => isTransitioning = false);
    }
    public void onStartBackButton()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        // Đảm bảo main menu bắt đầu ngoài bên trái
        mainMenu.anchoredPosition = new Vector2(-screenWidth, 0);

        // Tạo hai tween chạy song song
        Sequence seq = DOTween.Sequence();
        seq.Join(leversMenu.DOAnchorPosX(screenWidth, duration).SetEase(easeType));
        seq.Join(mainMenu.DOAnchorPosX(0, duration).SetEase(easeType));

        seq.OnComplete(() => isTransitioning = false);
    }
    public void OnCreditButton()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        // Đảm bảo creditMenu bắt đầu phía dưới (cùng x với mainMenu, y dưới màn hình)
        Vector2 targetPos = mainMenu.anchoredPosition;
        creditMenu.anchoredPosition = new Vector2(targetPos.x, -screenHeight);

        // Tạo hai tween chạy song song: mainMenu lên trên, creditMenu lên vị trí mainMenu hiện tại
        Sequence seq = DOTween.Sequence();
        seq.Join(mainMenu.DOAnchorPosY(screenHeight, duration).SetEase(easeType)); // đẩy mainMenu lên trên
        seq.Join(creditMenu.DOAnchorPos(targetPos, duration).SetEase(easeType));   // đưa credit lên vị trí start

        seq.OnComplete(() => isTransitioning = false);
    }
    public void OnCreditBackButton()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        // Đảm bảo mainMenu bắt đầu ở phía trên ngoài màn hình để kéo xuống
        mainMenu.anchoredPosition = new Vector2(mainMenu.anchoredPosition.x, screenHeight);

        // Tạo hai tween chạy song song: creditMenu xuống dưới, mainMenu về vị trí 0
        Sequence seq = DOTween.Sequence();
        seq.Join(creditMenu.DOAnchorPosY(-screenHeight, duration).SetEase(easeType));
        seq.Join(mainMenu.DOAnchorPosY(0, duration).SetEase(easeType));

        seq.OnComplete(() => isTransitioning = false);
    }
    public void OnTutorialButton()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        Vector2 targetPos = mainMenu.anchoredPosition;
        tutorialMenu.anchoredPosition = new Vector2(-screenWidth, targetPos.y);
        Sequence seq = DOTween.Sequence();
        seq.Join(mainMenu.DOAnchorPosX(screenWidth, duration).SetEase(easeType));
        seq.Join(tutorialMenu.DOAnchorPos(targetPos, duration).SetEase(easeType));
        seq.OnComplete(() => isTransitioning = false);
    }
    public void OnTutorialBackButton()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        mainMenu.anchoredPosition = new Vector2(screenWidth, mainMenu.anchoredPosition.y);
        Sequence seq = DOTween.Sequence();
        seq.Join(tutorialMenu.DOAnchorPosX(-screenWidth, duration).SetEase(easeType));
        seq.Join(mainMenu.DOAnchorPosX(0, duration).SetEase(easeType));
        seq.OnComplete(() => isTransitioning = false);
    }
}
