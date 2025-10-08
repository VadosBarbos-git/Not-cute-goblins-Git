
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OpenStartPanel : MonoBehaviour
{
    public Button Level1;
    public Button Level2;
    public Button Level3;
    public Button Level4;
    private SameResourses resources;
    public GameObject ClosePanel;
    private int NomberScene = 1;
    void Start()
    {
        Load();
        resources = GameObject.FindGameObjectWithTag("Menu").GetComponent<SameResourses>();
        openSameButton();

    }
    private void OnEnable()
    {
        if (resources == null)
            resources = GameObject.FindGameObjectWithTag("Menu").GetComponent<SameResourses>();
        openSameButton();
    }
    private void Load()
    {
        if (SaveManager.HasKey("VolumeMusic"))
            Settings.VolumeMusic = SaveManager.LoadFloat("VolumeMusic");
        Settings.Level2 = SaveManager.LoadBool("Level1");
        Settings.Level3 = SaveManager.LoadBool("Level2");
        Settings.Level4 = SaveManager.LoadBool("Level3");
    }
    private void openSameButton()
    {
        Image image2 = Level2.GetComponent<Image>();
        if (Settings.Level2)
        {
            image2.sprite = resources.BlueButton;
            Level2.interactable = true;
        }
        else
        {
            image2.sprite = resources.RedButton;
            Level2.interactable = false;
        }
        Image image3 = Level3.GetComponent<Image>();
        if (Settings.Level3)
        {
            image3.sprite = resources.BlueButton;
            Level3.interactable = true;
        }
        else
        {
            image3.sprite = resources.RedButton;
            Level3.interactable = false;
        }
        Image image4 = Level4.GetComponent<Image>();
        if (Settings.Level4)
        {
            image4.sprite = resources.BlueButton;
            Level4.interactable = true;
        }
        else
        {
            image4.sprite = resources.RedButton;
            Level4.interactable = false;
        }
    }
    public void LoadScene1()
    {
        NomberScene = 1;
        ClosePanel.SetActive(true);
    }
    public void LoadScene2()
    {
        NomberScene = 2;
        ClosePanel.SetActive(true);
    }
    public void LoadScene3()
    {
        NomberScene = 3;
        ClosePanel.SetActive(true);
    }
    public void LoadScene4()
    {
        NomberScene = 4;
        ClosePanel.SetActive(true);
    }
    public void LoadSameScene()
    {
        SceneManager.LoadScene(NomberScene);
    }

}
