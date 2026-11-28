using System.ComponentModel.DataAnnotations;

namespace _31241023054_PhanNhatHuy.Models;

public class ShippingDetail
{
    public int ID { get; set; }
    [Display(Name = "Họ và tên"), Required(ErrorMessage = "Vui lòng nhập họ tên."), StringLength(200)]
    public string Name { get; set; }
    [Display(Name = "Địa chỉ"), Required(ErrorMessage = "Vui lòng nhập địa chỉ."), StringLength(500)]
    public string Address { get; set; }
    [Display(Name = "Email"), Required(ErrorMessage = "Vui lòng nhập email."), EmailAddress(ErrorMessage = "Email không đúng định dạng."), StringLength(254)]
    public string Email { get; set; }
    [Display(Name = "Số điện thoại"), Required(ErrorMessage = "Vui lòng nhập số điện thoại."), Phone(ErrorMessage = "Số điện thoại không hợp lệ."), StringLength(30)]
    public string Mobile { get; set; }
    [Display(Name = "Ngày giao dự kiến"), DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime ReleaseDate { get; set; }
}
