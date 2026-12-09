using UnityEngine;
using System.Collections;

public class DownloadScreenController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameLogoController gameLogoController;
    [SerializeField] private DownloadButtonController downloadButtonController;
    [SerializeField] private RestartButtonController restartButtonController;

    [Header("Waiting Time")]
    [SerializeField] private float TimeUntilRestartButtonAppear = 2f;
    
    public void SwitchOnDownloadScreen()
    {
        SwitchOnDownloadButton();
        SwitchOnGameLogo();
        SwitchOnRestartButton();
    }

    private void SwitchOnGameLogo()
    {
        if (gameLogoController != null)
            gameLogoController.Show();
    }

    private void SwitchOnDownloadButton()
    {
        if (downloadButtonController != null)
            downloadButtonController.Show();
    }

    private void SwitchOnRestartButton()
    {
        if (restartButtonController != null)
            StartCoroutine(SwitchOnRestartButtonRoutine());
    }

    private IEnumerator SwitchOnRestartButtonRoutine()
    {
        yield return new WaitForSeconds(TimeUntilRestartButtonAppear);
        restartButtonController.Show();
    }

}
