
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [SerializeField] private GameObject gameplayHUD;

    public void HideHUD()
    {
        gameplayHUD.SetActive(false);
    }

    public void ShowHUD()
    {
        gameplayHUD.SetActive(true);
    }
}
