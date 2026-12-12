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

    private static readonly System.Collections.Generic.Dictionary<string, string> _ingredientMap = new System.Collections.Generic.Dictionary<string, string>
    {
        { "1", "сыр" },
        { "2", "кетчуп" },
        { "3", "котлета" },
        { "4", "огурец" },
        { "5", "специальный соус" },
        { "6", "булочка с кунжутом" },
        { "7", "две котлеты" },
    };

    private bool TryTranslate(string input, out string ingredient)
    {
        ingredient = null;
        if (string.IsNullOrWhiteSpace(input))
            return true; ;
        if (_ingredientMap.TryGetValue(input.Trim(), out ingredient))
            return true;

        ingredient = input.Trim();
        return true;
    }

    public void OnCheckClicked()
    {
        string[] raw = { _input1.text, _input2.text, _input3.text, _input4.text };
        string[] ingredients = new string[4];

        for (int i = 0; i < raw.Length; i++)
        {
            if (!TryTranslate(raw[i], out string ingredient))
            {
                _resultText.text = $"Поле {i + 1}: неизвестный ингредиент";
                return;
            }
            ingredients[i] = ingredient;
        }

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
        var filtered = new System.Collections.Generic.List<string>();
        foreach (var item in actual)
        {
            if (!string.IsNullOrWhiteSpace(item))
                filtered.Add(item.Trim());
        }

        if (filtered.Count != expected.Length) return false;

        bool[] used = new bool[expected.Length];
        foreach (string item in filtered)
        {
            bool found = false;
            for (int i = 0; i < expected.Length; i++)
            {
                if (used[i]) continue;
                if (string.Equals(item, expected[i], System.StringComparison.OrdinalIgnoreCase))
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
