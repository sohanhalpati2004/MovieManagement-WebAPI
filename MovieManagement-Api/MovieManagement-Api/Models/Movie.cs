using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MovieManagement_Api.Models;

public partial class Movie
{
    [Key]
    public int MovieId { get; set; }
    [StringLength(255)]
    public string MovieName { get; set; } = null!;
    public string? Actors { get; set; }
    public string? Actresses { get; set; }
    [StringLength(255)]
    public string Director { get; set; } = null!;
    [StringLength(255)]
    public string Producer { get; set; } = null!;
    [Column(TypeName = "datetime")]
    public DateTime ReleaseDate { get; set; }
    public string? Description { get; set; }
    [Column(TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }
    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }
}
