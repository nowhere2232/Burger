using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Logs : MonoBehaviour
{
    [SerializeField] private GameObject _logPanel;
    [SerializeField] private RectTransform _content;
    [SerializeField] private TMP_Text _logEntryPrefab;
    [SerializeField] private int _maxEntries = 5;

    private readonly List<TMP_Text> _entries = new List<TMP_Text>();

    public void Log(string message)
    {
        if (_logEntryPrefab == null || _content == null) return;

        var entry = Instantiate(_logEntryPrefab, _content);
        entry.text = message;
        _entries.Add(entry);

        while (_entries.Count > _maxEntries)
        {
            var old = _entries[0];
            _entries.RemoveAt(0);
            Destroy(old.gameObject);
        }

        Canvas.ForceUpdateCanvases();
        var scroll = _content.parent.GetComponent<ScrollRect>();
        if (scroll != null)
            scroll.verticalNormalizedPosition = 0f;
    }

    public void OpenLogPanel()
    {
        if (_logPanel != null)
            _logPanel.SetActive(true);
    }

    public void CloseLogPanel()
    {
        if (_logPanel != null)
            _logPanel.SetActive(false);
    }

    public void ClearLog()
    {
        foreach (var e in _entries)
            if (e != null) Destroy(e.gameObject);
        _entries.Clear();
    }
}
