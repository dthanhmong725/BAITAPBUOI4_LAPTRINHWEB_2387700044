using System.ComponentModel.DataAnnotations;

namespace BAI4.Models
{
    public class Todo
    {
        [Required(ErrorMessage = "Mã công việc không được để trống")]
        [Range(1, int.MaxValue, ErrorMessage = "Mã công việc phải lớn hơn 0")]
        [Display(Name = "Mã công việc")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên công việc không được để trống")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Tên công việc phải từ 1 đến 200 ký tự")]
        [Display(Name = "Tên công việc")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Trạng thái")]
        public bool IsCompleted { get; set; }
    }
}
