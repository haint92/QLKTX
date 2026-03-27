using System.ComponentModel.DataAnnotations;

namespace QLKTX.Models;

public class Phong
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Số phòng là bắt buộc")]
    [StringLength(10, ErrorMessage = "Số phòng không vượt quá 10 ký tự")]
    public string SoPhong { get; set; } = string.Empty;

    [Range(1, 100, ErrorMessage = "Tầng phải từ 1 đến 100")]
    public int Tang { get; set; }

    [Range(1, 100, ErrorMessage = "Sức chứa phải từ 1 đến 100 người")]
    public int SucChua { get; set; }

    [Range(0, 100, ErrorMessage = "Số người hiện có không hợp lệ")]
    public int SoNguoiHienCo { get; set; }

    [Range(0, 100000000, ErrorMessage = "Giá tháng không hợp lệ")]
    [DisplayFormat(DataFormatString = "{0:N0}")]
    public decimal GiaThang { get; set; }

    [Required(ErrorMessage = "Trạng thái là bắt buộc")]
    public string TrangThai { get; set; } = "Trống"; // Trống, Đầy, Bảo trì

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
    public DateTime NgayTao { get; set; } = DateTime.Now;

    [StringLength(500, ErrorMessage = "Ghi chú không vượt quá 500 ký tự")]
    public string GhiChu { get; set; } = string.Empty;

    public virtual ICollection<NguoiO> NguoiO { get; set; } = new List<NguoiO>();
    public virtual ICollection<SuaChua> SuaChua { get; set; } = new List<SuaChua>();
    public virtual ICollection<NguoiRaVao> NguoiRaVao { get; set; } = new List<NguoiRaVao>();
}

public class NguoiO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã công nhân là bắt buộc")]
    [StringLength(20, ErrorMessage = "Mã công nhân không vượt quá 20 ký tự")]
    public string MaCongNhan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Họ tên là bắt buộc")]
    [StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự")]
    public string HoTen { get; set; } = string.Empty;

    [Required(ErrorMessage = "CMND là bắt buộc")]
    [StringLength(15, ErrorMessage = "CMND không vượt quá 15 ký tự")]
    public string CMND { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    [StringLength(15, ErrorMessage = "Số điện thoại không vượt quá 15 ký tự")]
    public string SoDienThoai { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Số điện thoại người thân không hợp lệ")]
    [StringLength(15, ErrorMessage = "Số điện thoại không vượt quá 15 ký tự")]
    public string SoDienThoaiNguoiThan { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Quan hệ không vượt quá 50 ký tự")]
    public string QuanHe { get; set; } = string.Empty; // Công nhân, Thời vụ, Nhân viên

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
    public DateTime NgayNhapO { get; set; } = DateTime.Now;

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
    public DateTime? NgayRaO { get; set; }

    public string TrangThai { get; set; } = "Đang ở"; // Đang ở, Đã ra

    [Required(ErrorMessage = "Phòng là bắt buộc")]
    public int PhongId { get; set; }

    [StringLength(500, ErrorMessage = "Ghi chú không vượt quá 500 ký tự")]
    public string GhiChu { get; set; } = string.Empty;
    public string QueQuan { get; set; } = string.Empty;

    public virtual Phong? Phong { get; set; }
}

public class VatTu
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên vật tư là bắt buộc")]
    [StringLength(100, ErrorMessage = "Tên vật tư không vượt quá 100 ký tự")]
    public string TenVatTu { get; set; } = string.Empty;

    [Range(0, 10000, ErrorMessage = "Số lượng không hợp lệ")]
    public int SoLuong { get; set; }

    [StringLength(20, ErrorMessage = "Đơn vị không vượt quá 20 ký tự")]
    public string DonVi { get; set; } = string.Empty;

    [Range(0, 100000000, ErrorMessage = "Giá tiền không hợp lệ")]
    [DisplayFormat(DataFormatString = "{0:N0}")]
    public decimal GiaTien { get; set; }

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
    public DateTime NgayNhap { get; set; } = DateTime.Now;

    [StringLength(100, ErrorMessage = "Nhân sự không vượt quá 100 ký tự")]
    public string NhanSu { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Ghi chú không vượt quá 500 ký tự")]
    public string GhiChu { get; set; } = string.Empty;
}

public class SuaChua
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Phòng là bắt buộc")]
    public int PhongId { get; set; }

    [Required(ErrorMessage = "Mô tả là bắt buộc")]
    [StringLength(500, ErrorMessage = "Mô tả không vượt quá 500 ký tự")]
    public string MoTa { get; set; } = string.Empty;

    public string TrangThai { get; set; } = "Chưa sửa"; // Chưa sửa, Đang sửa, Đã sửa

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
    public DateTime NgayBaoCao { get; set; } = DateTime.Now;

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
    public DateTime? NgayHoanThanh { get; set; }

    [Range(0, 100000000, ErrorMessage = "Chi phí không hợp lệ")]
    [DisplayFormat(DataFormatString = "{0:N0}")]
    public decimal ChiPhi { get; set; }

    [StringLength(100, ErrorMessage = "Nhân viên sửa không vượt quá 100 ký tự")]
    public string NhanVienSua { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Ghi chú không vượt quá 500 ký tự")]
    public string GhiChu { get; set; } = string.Empty;

    public virtual Phong? Phong { get; set; }
}

public class NguoiRaVao
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Họ tên là bắt buộc")]
    [StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự")]
    public string HoTen { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    [StringLength(15, ErrorMessage = "Số điện thoại không vượt quá 15 ký tự")]
    public string SoDienThoai { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Mô tả không vượt quá 500 ký tự")]
    public string MoTa { get; set; } = string.Empty;

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    public DateTime NgayGio { get; set; } = DateTime.Now;

    public string LoaiRaVao { get; set; } = "Vào"; // Vào, Ra

    [Required(ErrorMessage = "Phòng là bắt buộc")]
    public int PhongId { get; set; }

    [StringLength(500, ErrorMessage = "Ghi chú không vượt quá 500 ký tự")]
    public string GhiChu { get; set; } = string.Empty;

    public virtual Phong? Phong { get; set; }
}
