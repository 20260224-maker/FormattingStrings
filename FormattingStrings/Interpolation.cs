namespace FormattingStrings;

public static class Interpolation
{
    public static string GetDepositCsv(int id, string name, string iban, decimal deposit, decimal balance, double interestRate)
    {
        return FormattableString.Invariant($"{id},\"{name}\",{balance:F2},\"{interestRate:P2}\",\"{deposit:C4}\",{iban}");
    }

    public static string GetProductCsv(int id, string name, int supplierId, int categoryId, string quantityPerUnit, double unitPrice, int unitInStock, int unitsOnOrder, int reorderLevel, bool discontinued)
    {
        return FormattableString.Invariant($"{id},\"{name}\",{supplierId},{categoryId},\"{quantityPerUnit}\",{unitPrice:F2},{unitInStock},{unitsOnOrder},{reorderLevel},{(discontinued ? 0 : 1)}");
    }

    public static string GetDepositJson(int id, string name, string iban, decimal deposit, decimal balance, double interestRate)
    {
        return FormattableString.Invariant($"{{ \"id\": {id}, \"name\": \"{name}\", \"balance\": {balance:F2}, \"rate\": {interestRate:F2}, \"deposit\": {deposit:F4}, \"account\": \"{iban}\" }}");
    }

    public static string GetProductXml(int id, string name, int supplierId, int categoryId, string quantityPerUnit, double unitPrice, int unitInStock, int unitsOnOrder, int reorderLevel, bool discontinued)
    {
        return FormattableString.Invariant($"<product id=\"{id}\" name=\"{name}\" category=\"{categoryId}\" available=\"{(discontinued ? "Yes" : "No")}\"><supplier>{supplierId}</supplier><quantity>{quantityPerUnit}</quantity><price>{unitPrice:F4}</price><stock>{unitInStock}</stock><ordered>{unitsOnOrder}</ordered><reorder>{reorderLevel}</reorder></product>");
    }

    public static string GetDepositTable(int id, string name, string iban, decimal deposit, decimal balance, double interestRate)
    {
        return FormattableString.Invariant($"| {id,5} | {name,-20} | {balance,-24:C4} | {interestRate,4:P0} | {deposit,-15:N2} | {iban,-25} |");
    }

    public static string GetProductList(int id, string name, int supplierId, int categoryId, string quantityPerUnit, double unitPrice, int unitInStock)
    {
        return FormattableString.Invariant($"{id,-5}{name,-25}{categoryId,3} {unitPrice,-9:C2}{unitInStock,3} {quantityPerUnit,-20}");
    }
}
