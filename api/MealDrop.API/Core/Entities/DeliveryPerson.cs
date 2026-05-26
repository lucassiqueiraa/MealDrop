using MealDrop.API.Core.Enums;

namespace MealDrop.API.Core.Entities;

public class DeliveryPerson : BaseEntity
{
    public DeliveryPerson(string fullName, string email, DateTime birthDate, string document, string phoneNumber,
        string fullAddress)
    {
        FullName = fullName;
        Email = email;
        BirthDate = birthDate;
        Document = document;
        PhoneNumber = phoneNumber;
        FullAddress = fullAddress;
        StatusEnum = DeliveryPersonStatusEnum.Available;
    }

    public string FullName { get; set; }
    public string Email { get; set; }
    public DateTime BirthDate { get; set; }
    public string Document { get; set; }
    public string PhoneNumber { get; set; }
    public string FullAddress { get; set; }

    public DeliveryPersonStatusEnum StatusEnum { get; set; }
    // public DeliveryPersonStatus Status { get; set; } = DeliveryPersonStatus.Available;
}