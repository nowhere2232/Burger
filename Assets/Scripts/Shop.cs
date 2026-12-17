using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Shop : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text _consoleText;
    [SerializeField] private TMP_Text _totalText;
    [SerializeField] private TMP_Text[] _nameTexts;
    [SerializeField] private TMP_Text[] _priceTexts;

    [Serializable] public class ShopItem
    {
        public string Name;
        public int Price;
        public string Value;
    }

    private readonly List<ShopItem> _cart = new List<ShopItem>();

    private readonly List<ShopItem> _allItems = new List<ShopItem>
    {
        new ShopItem { Name = "Хлеб",   Price = 40 },
        new ShopItem { Name = "Молоко", Price = 80 },
        new ShopItem { Name = "Сыр",    Price = 150 },
        new ShopItem { Name = "Яблоко", Price = 30 },
    };

    private const int MaxLogLines = 5;
    private readonly List<string> _logLines = new List<string>();

    private void Log(string message)
    {
        _logLines.Add(message);
        while (_logLines.Count > MaxLogLines)
            _logLines.RemoveAt(0);

        _consoleText.text = string.Join("\n", _logLines);
    }

    private void Start()
    {
        RefreshNameTexts();
        RefreshPriceTexts();
        UpdateTotal();
    }

    public bool TryAddToCart(ShopItem item)
    {
        if (item == null) return false;
        _cart.Add(item);
        Log($"Куплено: {item.Name} за {item.Price}");
        UpdateTotal();
        return true;
    }

    public void NextDay()
    {
        foreach (var item in _allItems)
            item.Price *= 2;

        Log("--- Наступил следующий день, цены выросли вдвое ---");
        RefreshPriceTexts();
        UpdateTotal();
        PrintCart();
    }

    public int PrintCart()
    {
        int sum = 0;
        foreach (var item in _cart)
        {
            Log($"{item.Name}: {item.Price}");
            sum += item.Price;
        }
        Log($"Итого: {sum} руб.");
        return sum;
    }

    public int GetCartStats(out int total)
    {
        total = 0;
        foreach (var item in _cart) total += item.Price;
        return _cart.Count;
    }

    public void BuyBread() => TryAddToCart(_allItems[0]);
    public void BuyMilk() => TryAddToCart(_allItems[1]);
    public void BuyCheese() => TryAddToCart(_allItems[2]);
    public void BuyApple() => TryAddToCart(_allItems[3]);

    private void RefreshNameTexts()
    {
        if (_nameTexts == null) return;
        for (int i = 0; i < _allItems.Count && i < _nameTexts.Length; i++)
        {
            if (_nameTexts[i] != null)
                _nameTexts[i].text = _allItems[i].Name;
        }
    }

    private void RefreshPriceTexts()
    {
        if (_priceTexts == null) return;
        for (int i = 0; i < _allItems.Count && i < _priceTexts.Length; i++)
        {
            if (_priceTexts[i] != null)
                _priceTexts[i].text = $"{_allItems[i].Price} руб.";
        }
    }

    private void UpdateTotal()
    {
        int total;
        int count = GetCartStats(out total);
        if (_totalText != null)
            _totalText.text = $"В корзине: {count} шт., на {total} руб.";
    }
}
