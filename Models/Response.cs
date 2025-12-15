using System.ComponentModel.DataAnnotations;

namespace SurveyTool.Models;

public class Response
{
    [Key]
    public int Id { get; set; }
    public Answer? Answer { get; set; }
    public int? AnswerId { get; set; }
    public int QuestionId { get; set; }
    public Question Question { get; set; }
    public string? Text { get; set; }
}
