using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SurveyTool.Models;

public class Question
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int QuestionTypeId { get; set; }
    [Required]
    public QuestionType QuestionType { get; set; }
    [Required]
    public string Text { get; set; }
    public float? Weight { get; set; }
    public ICollection<Answer> Answers { get; set; } = [];
    public ICollection<Response> Responses { get; set; } = [];
    public int SurveyId { get; set; }
    [JsonIgnore]
    public Survey Survey { get; set; }
}
