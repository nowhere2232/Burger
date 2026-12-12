using UnityEngine;

public class PanelSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject[] _panels;

    public void ShowOnly(GameObject panel)
    {
        foreach (var p in _panels)
        {
            if (p != null)
                p.SetActive(p == panel);
        }
    }

    public void OpenBurgerPanel() => ShowOnly(_panels[0]);
    public void OpenShopPanel() => ShowOnly(_panels[1]);
}
