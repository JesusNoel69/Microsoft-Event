using System.ComponentModel.DataAnnotations;
namespace EventEase.Models
{
  public class EventModel : IValidatableObject
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is requird")]
    [StringLength(100, ErrorMessage = "Name cannot exced 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date is required")]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Location is required")]
    [StringLength(200, ErrorMessage = "Location cannot exced 200 characters")]
    public string Location { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
      if (Date.Date < DateTime.Today)
      {
        yield return new ValidationResult("Date cannot be passed today", new[] { nameof(Date) });
      }
    }
  }
}
