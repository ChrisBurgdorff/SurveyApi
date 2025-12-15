using System.ComponentModel.DataAnnotations;

namespace SurveyTool.Models;

public class QuestionType
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
}
