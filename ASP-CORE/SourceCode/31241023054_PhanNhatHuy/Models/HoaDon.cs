using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace _31241023054_PhanNhatHuy.Models;

[Index(nameof(CheckoutToken), IsUnique = true)]
public class HoaDon
{
    [Key]
    public int MaHoaDon { get; set; }
    public IList<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    [Column(TypeName = "decimal(18,2)")]
    public decimal TongTien { get; set; }
    public DateTime NgayLap { get; set; }
    public int? MaKhachHang { get; set; }
    public Guid CheckoutToken { get; set; }
    [ForeignKey(nameof(ShippingDetailObj))]
    public int? ShippingDetailID { get; set; }
    public ShippingDetail ShippingDetailObj { get; set; }
}
