using Data.Entities;

namespace Data.Validator;

public static class EntityValidator
{
    public static void ValidateOrder(Order order)
    {
        if (order.Quantity <= 0)
            throw new ArgumentException("Кількість товару в чеку має бути більшою за 0.");
        if (order.ActualPrice < 0 || order.TotalSum < 0)
            throw new ArgumentException("Ціна та сума чека не можуть бути від'ємними.");
        if (order.MedicationId.HasValue == order.ProductId.HasValue)
            throw new ArgumentException("У позиції чека має бути вказаний або препарат, або медичний виріб.");
    }

    public static void ValidateSupply(Supply supply)
    {
        if (string.IsNullOrWhiteSpace(supply.TtnNumber))
            throw new ArgumentException("Номер ТТН є обов'язковим.");
        if (supply.QuantityReceived <= 0)
            throw new ArgumentException("Кількість отриманого товару має бути більшою за 0.");
        if (supply.MedicationId.HasValue == supply.ProductId.HasValue)
            throw new ArgumentException("У поставці має бути вказаний або препарат, або медичний виріб.");
    }
}