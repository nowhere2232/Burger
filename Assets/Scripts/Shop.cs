using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Shop : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text _consoleText;
    [SerializeField] private TMP_Text _totalText;
    [SerializeField] private TMP_Text[] _priceTexts;

    [Serializable] public class ShopItem
    {
        public string Name;
        public int Price;
    }

    private readonly List<ShopItem> _cart = new List<ShopItem>();

    private readonly List<ShopItem> _allItems = new List<ShopItem>
    {
        new ShopItem { Name = "Хлеб",   Price = 40 },
        new ShopItem { Name = "Молоко", Price = 80 },
        new ShopItem { Name = "Сыр",    Price = 150 },
        new ShopItem { Name = "Яблоко", Price = 30 },
    };

    private void Start()
    {
        _refreshPriceTexts();
        _updateTotal();
    }

    public bool TryAddToCart(ShopItem item)
    {
        if (item == null) return false;
        _cart.Add(item);
        _log($"Куплено: {item.Name} за {item.Price}");
        _updateTotal();
        return true;
    }

    public void NextDay()
    {
        foreach (var item in _allItems)
            item.Price *= 2;

        _log("--- Наступил следующий день, цены выросли вдвое ---");
        _refreshPriceTexts();
        _updateTotal();
        PrintCart();
    }

    public int PrintCart()
    {
        int sum = 0;
        foreach (var item in _cart)
        {
            _log($"{item.Name}: {item.Price}");
            sum += item.Price;
        }
        _log($"Итого: {sum}");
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

    private void _refreshPriceTexts()
    {
        if (_priceTexts == null) return;
        for (int i = 0; i < _allItems.Count && i < _priceTexts.Length; i++)
        {
            if (_priceTexts[i] != null)
                _priceTexts[i].text = _allItems[i].Price.ToString();
        }
    }

    private void _updateTotal()
    {
        int total;
        int count = GetCartStats(out total);
        if (_totalText != null)
            _totalText.text = $"В корзине: {count} шт., на {total} руб.";
    }

    private void _log(string message)
    {
        if (_consoleText != null)
            _consoleText.text += message + "\n";
        else
            print(message);
    }
}
