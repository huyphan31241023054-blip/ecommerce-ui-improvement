using System.ComponentModel.DataAnnotations;

namespace _31241023054_PhanNhatHuy.Models;

public class Genre
{
    [Key]
    public int ID { get; set; }

    [Display(Name = "Tên thể loại")]
    [Required(ErrorMessage = "Nhập tên thể loại.")]
    [StringLength(200, ErrorMessage = "Tên thể loại tối đa 200 ký tự.")]
    public string Name { get; set; }

    public virtual IList<Movie> Movies { get; set; } = new List<Movie>();
}
