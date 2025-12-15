using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SurveyTool.Models;

public class Answer
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Text { get; set; }
    [Required]
    [JsonIgnore]
    public Question Question { get; set; }
    [Required]
    public int QuestionId { get; set; }
    public float? Score { get; set; }
}
