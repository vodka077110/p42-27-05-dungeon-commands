// Торговец: список товаров и покупка. Товары не заканчиваются.

public class Shop
{
    private readonly Item[] _goods;

    public Shop(Item[] goods)
    {
        _goods = goods;
    }

    public int Count => _goods.Length;

    // Товар по индексу (индексы с 0). Если такого товара нет — null.
    public Item Get(int index)
    {
        if (index < 0 || index >= _goods.Length)
            return null;
        return _goods[index];
    }

    // Игрок покупает товар с номером number (номера с 1, как в списке товаров).
    // Возвращает сообщение для игрока.
    // Покупка не удаётся, если такого товара нет, в сумке нет места или не хватает золота.
    // Если покупка не удалась, золото игрока не меняется.
    public string Buy(Player player, int number)
    {
        Item item = Get(number - 1);
        if (item == null)
            return "У торговца нет товара с номером " + number + ".";

        if (player.Bag.IsFull)
            return "В сумке нет места.";

        if (!player.SpendGold(item.Price))
            return "Не хватает золота: нужно " + item.Price + ", у вас " + player.Gold + ".";

        player.Bag.Add(item);
        return "Вы купили: " + item.Name + " за " + item.Price + " зол.";
    }

    // Игрок продаёт предмет номер number из своей сумки (номера с 1, как в сумке).
    // Возвращает сообщение для игрока.
    // Торговец платит половину цены с округлением вниз (деление целых чисел так и округляет).
    // Ключ продать нельзя. Если предмета нет или продажа не удалась, ничего не меняется.
    public string Sell(Player player, int number)
    {
        int index = number - 1;                 // в массиве счёт с 0, а игрок считает с 1

        Item item = player.Bag.Get(index);
        if (item == null)
            return "В сумке нет предмета с номером " + number + ".";

        if (item.Kind == Item.Key)
            return item.Name + " продать нельзя.";

        int price = item.Price / 2;
        player.Bag.RemoveAt(index);
        player.AddGold(price);
        return "Вы продали: " + item.Name + " за " + price + " зол.";
    }
}
