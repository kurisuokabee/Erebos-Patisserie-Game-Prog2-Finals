using Unity.Cinemachine;
using UnityEngine;

public class CameraTriggerManager : MonoBehaviour
{
    public CinemachineCamera bakeryVC;
    public CinemachineCamera mortalVC;
    public CinemachineCamera elysiumVC;

    public enum Area { Bakery, Mortal, Elysium }
    
    void Start()
    {
        SetCamera(bakeryVC); // default
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // Decide which trigger this is based on tag
        switch (gameObject.tag)
        {
            case "BakeryTrigger":
                LoadingScreen.instance.ShowLoading();
                Player.instance.FromMortaltoBakeryPlayer();
                SwitchTo(Area.Bakery);
                break;

            case "MortalTrigger":
                LoadingScreen.instance.ShowLoading();
                Player.instance.FromBakeryPlayer();
                SwitchTo(Area.Mortal);
                break;

            case "ElysiumTrigger":
                LoadingScreen.instance.ShowLoading();
                Player.instance.FromMortaltoElysiumPlayer();
                SwitchTo(Area.Elysium);
                break;

            case "ElyMorTrigger": 
                LoadingScreen.instance.ShowLoading();
                Player.instance.FromElysiumtoMortalPlayer();
                SwitchTo(Area.Mortal);
            break;   
        }
    }

    private void SwitchTo(Area area)
    {
        // Default all cameras
        bakeryVC.Priority = 0;
        mortalVC.Priority = 0;
        elysiumVC.Priority = 0;

        // Activate desired camera
        switch (area)
        {
            case Area.Bakery:
                bakeryVC.Priority = 10;
                break;
            case Area.Mortal:
                mortalVC.Priority = 10;
                break;
            case Area.Elysium:
                elysiumVC.Priority = 10;
                break;
        }
    }

    void SetCamera(CinemachineCamera cam)
    {
        bakeryVC.Priority = 0;
        mortalVC.Priority = 0;
        elysiumVC.Priority = 0;
        cam.Priority = 10;
    }
}
