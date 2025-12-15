using Microsoft.AspNetCore.Mvc.RazorPages.Infrastructure;
using System.ComponentModel.DataAnnotations;

namespace SurveyTool.Models;

public class Survey
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Title { get; set; }
    [Required]
    public string Description { get; set; }
    public ICollection<Question> Questions { get; set; }
    public float FinalScore()
    {
        float score = 0f;
        foreach (var question in this.Questions)
        {
            Console.WriteLine("In the first for");
            foreach (var response in question.Responses)
            {
                Console.WriteLine("In the second for");
                if (response.Answer is not null &&
                    response.Answer.Score is not null &&
                    question.Weight is not null)
                {
                    Console.WriteLine("Adding to the score");
                    score += (float)(response.Answer.Score * question.Weight);
                }
                else
                {
                    Console.WriteLine("something was null!");
                }
            }
        }
        return score;
    }
}
