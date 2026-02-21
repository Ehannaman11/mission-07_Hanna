using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HiltonFilmCollection.Models;

[Table("Movies")]
public class Movie
{
    [Key]
    public int MovieId { get; set; }

    // Foreign key to the Categories table
    public int CategoryId { get; set; }

    // Required: title must be provided before saving
    [Required(ErrorMessage = "Title is required.")]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    // Required: year must be between 1888 (first film ever made) and 2099
    [Required(ErrorMessage = "Year is required.")]
    [Range(1888, 2099, ErrorMessage = "Year must be between 1888 and 2099.")]
    [Display(Name = "Year")]
    public int Year { get; set; }

    [Display(Name = "Director")]
    public string? Director { get; set; }

    [Display(Name = "Rating")]
    public string? Rating { get; set; }

    // Required: must explicitly indicate whether the film has been edited for content
    [Required]
    [Display(Name = "Edited")]
    public bool Edited { get; set; }

    [Display(Name = "Lent To")]
    public string? LentTo { get; set; }

    // Required: must explicitly indicate whether the film has been copied to Plex
    [Required]
    [Display(Name = "On Plex")]
    public bool CopiedToPlex { get; set; }

    [Display(Name = "Notes")]
    public string? Notes { get; set; }

    // Navigation property — loaded via .Include()
    public Category? Category { get; set; }
}
