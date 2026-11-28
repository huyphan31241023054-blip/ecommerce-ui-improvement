using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using _31241023054_PhanNhatHuy.Validation;

namespace _31241023054_PhanNhatHuy.Models;

public class Movie
{
    public int ID { get; set; }

    [Display(Name = "Tiêu đề")]
    [Required(ErrorMessage = "Nhập tiêu đề phim.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Tiêu đề phải dài từ 3 đến 200 ký tự.")]
    public string Title { get; set; }

    [Display(Name = "Tóm tắt")]
    [StringLength(int.MaxValue, MinimumLength = 3, ErrorMessage = "Tóm tắt phải có ít nhất 3 ký tự.")]
    public string Summary { get; set; }

    [Display(Name = "Ngày phát hành")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [CheckDateGreaterThanToday]
    public DateTime ReleaseDate { get; set; }

    [Display(Name = "Thể loại")]
    [StringLength(10)]
    [GenreAttribute]
    public string Genre { get; set; }

    [ForeignKey(nameof(GenreObj))]
    [Display(Name = "Thể loại")]
    public int? GenreID { get; set; }
    public virtual Genre GenreObj { get; set; }

    [Display(Name = "Giá")]
    [Range(5000, double.MaxValue, ErrorMessage = "Giá phải từ 5.000 đồng trở lên.")]
    [Column(TypeName = "decimal(18,2)")]
    [DisplayFormat(DataFormatString = "{0:N0}")]
    public decimal Price { get; set; }

    [Display(Name = "Xếp hạng")]
    [Range(1, 5, ErrorMessage = "Xếp hạng phải từ 1 đến 5.")]
    public double Rated { get; set; }

    public string PicturePath { get; set; }

    [NotMapped]
    [Display(Name = "Hình ảnh")]
    public IFormFile PictureUpload { get; set; }
}

