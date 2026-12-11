using System;
using TMPro;
using UnityEngine;

public class Burger : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] private TMP_InputField _input1;
    [SerializeField] private TMP_InputField _input2;
    [SerializeField] private TMP_InputField _input3;
    [SerializeField] private TMP_InputField _input4;

    [Header("Output")]
    [SerializeField] private TMP_Text _resultText;

    public void OnCheckClicked()
    {
        string[] ingredients =
        {
            _input1.text.Trim(),
            _input2.text.Trim(),
            _input3.text.Trim(),
            _input4.text.Trim()
        };

        if (TryMakeBurger(ingredients, out string burger))
            _resultText.text = $"Получился: {burger}";
        else
            _resultText.text = "Это не бургер, ингредиенты не совпали";
    }

    public void OnResetClicked()
    {
        _input1.text = "";
        _input2.text = "";
        _input3.text = "";
        _input4.text = "";
        _resultText.text = "";
    }

    private bool TryMakeBurger(string[] ingredients, out string result)
    {
        if (IsMatch(ingredients, "сыр", "кетчуп", "котлета", "огурец"))
        {
            result = "чизбургер";
            return true;
        }

        if (IsMatch(ingredients, "специальный соус", "булочка с кунжутом", "две котлеты"))
        {
            result = "биг мак";
            return true;
        }

        result = null;
        return false;
    }

    private bool IsMatch(string[] actual, params string[] expected)
    {
        if (actual.Length != expected.Length) return false;

        bool[] used = new bool[expected.Length];

        foreach (string item in actual)
        {
            if (string.IsNullOrEmpty(item)) return false;

            bool found = false;
            for (int i = 0; i < expected.Length; i++)
            {
                if (used[i]) continue;
                if (string.Equals(item, expected[i], StringComparison.OrdinalIgnoreCase))
                {
                    used[i] = true;
                    found = true;
                    break;
                }
            }
            if (!found) return false;
        }
        return true;
    }
}
