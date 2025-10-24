using UnityEngine;

public class Menuchange : MonoBehaviour
{
    public GameObject videoPanel;
    public GameObject mathPanel;
    public GameObject kebabPanel;
    

    public void changeThat (string nameOfPanel)
    {
        videoPanel.SetActive(nameOfPanel == "video");
        mathPanel.SetActive(nameOfPanel == "math");
        kebabPanel.SetActive(nameOfPanel == "kebab");
    }
}
