namespace MealDrop.API.Core.Entities;

public class CustomerAddress : BaseEntity
{
    public CustomerAddress(string nickname, string address1, string? address2, string zipCode, string district,
        string city, string state, string country, Guid customerId)
    {
        Nickname = nickname;
        Address1 = address1;
        Address2 = address2;
        ZipCode = zipCode;
        District = district;
        City = city;
        State = state;
        Country = country;
        CustomerId = customerId;
    }

    public string Nickname { get; set; }
    public string Address1 { get; set; }
    public string? Address2 { get; set; }
    public string ZipCode { get; set; }
    public string District { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
    public Guid CustomerId { get; set; }
}