namespace MiniSupermarket.WinForms;

public sealed class FormCustomerManagement : ManagementForm<CustomerDto>
{
    public FormCustomerManagement() : base("Quản lý khách hàng", "customers", "Họ tên", "Số điện thoại",
        nameof(CustomerDto.CustomerId), nameof(CustomerDto.FullName), nameof(CustomerDto.PhoneNumber))
    {
    }

    protected override CustomerDto CreateItem(string name, string extra)
    {
        return new CustomerDto { FullName = name, PhoneNumber = extra };
    }

    protected override (int Id, string Name, string Extra) ReadItem(CustomerDto item)
    {
        return (item.CustomerId, item.FullName, item.PhoneNumber ?? "");
    }
}

public sealed class CustomerDto
{
    public int CustomerId { get; set; }
    public string FullName { get; set; } = "";
    public string? PhoneNumber { get; set; }
}