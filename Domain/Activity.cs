using System;
using System.ComponentModel.DataAnnotations;
namespace Domain;

public class Activity
{

    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string? Title { get; set; }
    public DateTime Date { get; set; }
    public required string Description { get; set; }
    public required string Category { get; set; }
    public bool isCancelled { get; set; }


    //LOCATION   prps
    public required string City { get; set; }

    public required string Venue { get; set; }

      public double Latitude { get; set; }
        public double Longitude { get; set; }
        
}