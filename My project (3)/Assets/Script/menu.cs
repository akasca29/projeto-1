using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class Menu : MonoBehaviour
{
    [SerializeField]
    private GameObject menuprincipal;

    [SerializeField]
    private GameObject menuopcoes;

    [SerializeField]
    private Slider sliderVolume;

    [SerializeField]
    private Scrollbar scrollbarVolume;

    [SerializeField]
    private TMP_Text textNome;

    public void LoadGameScene()
    {
        SceneManager.LoadScene(0);
    }

    public void ToOptionsMenu()
    {
        menuprincipal.SetActive(false);
        menuopcoes.SetActive(true);
    }

    public void BackToMainMenu()
    {
        menuopcoes.SetActive(false);
        menuprincipal.SetActive(true);
    }
    public void OnVolumeChange()
    {
        Debug.Log(sliderVolume.value);
    }

    public void OnVolumeSFX()
    {
        Debug.Log(scrollbarVolume.value);
    }

    public void SetPlayerUsername(TMP_InputField input)
    {
        textNome.text = input.text;
    }
}
