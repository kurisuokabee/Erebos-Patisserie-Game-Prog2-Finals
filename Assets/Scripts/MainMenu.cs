using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{   
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
       
    }
    public void PlayGame()
    {
        SceneManager.LoadScene("BakeryScene");
        Time.timeScale = 0;
    }

    public void StartAnimation()
    {
        animator.SetBool("gameStart", true);
    }
}