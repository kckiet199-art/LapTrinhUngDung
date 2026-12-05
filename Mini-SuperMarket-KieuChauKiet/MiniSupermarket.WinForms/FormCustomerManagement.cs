namespace MiniSupermarket.WinForms;

public sealed class FormCustomerManagement : ManagementForm<CustomerDto>
{
    public FormCustomerManagement() : base("Quản lý khách hàng", "customers", "Họ tên", "Số điện thoại",
        nameof(CustomerDto.CustomerId), nameof(CustomerDto.FullName), nameof(CustomerDto.PhoneNumber),
        canDelete: SessionManager.CurrentRole == "Admin")
    {
    }

    protected override CustomerDto CreateItem(string name, string extra)
    {
        return new CustomerDto { FullName = name, PhoneNumber = extra };
    }

    protected override CustomerDto EditItem(CustomerDto item, string name, string extra)
    {
        return item with { FullName = name, PhoneNumber = extra };
    }

    protected override (int Id, string Name, string Extra) ReadItem(CustomerDto item)
    {
        return (item.CustomerId, item.FullName, item.PhoneNumber ?? "");
    }
}

public sealed record CustomerDto
{
    public int CustomerId { get; set; }
    public string FullName { get; set; } = "";
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public int RewardPoints { get; set; }
    public string MembershipRank { get; set; } = "Chuẩn";
}
