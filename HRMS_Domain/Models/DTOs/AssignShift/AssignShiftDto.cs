using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

public class AssignShiftDto
{
    public int AssignShiftId { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public short ShiftId { get; set; }

    [Required]
    public DateTime FromDate { get; set; }

    [Required]
    public DateTime ToDate { get; set; }


}
public class AssignShiftExcelDto
{
    public string UserName { get; set; }
    public string ShiftName { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
}

public class UploadExcelDto
{

    [Required]
    public IFormFile File { get; set; }
}
