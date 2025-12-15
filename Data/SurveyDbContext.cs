namespace SurveyTool.Data;

using Microsoft.EntityFrameworkCore;
using SurveyTool.Models;

public class SurveyDbContext : DbContext
{
    // Constructor
    public SurveyDbContext(DbContextOptions<SurveyDbContext> options) : base(options)
    {
    }

    // Tables
    public DbSet<Answer> Answers { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<QuestionType> QuestionTypes { get; set; }
    public DbSet<Response> Responses { get; set; }
    public DbSet<Survey> Surveys { get; set; }

    // Seed data
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<QuestionType>().HasData(
            new QuestionType { Id = 1, Name = "Single Choice" },
            new QuestionType { Id = 2, Name = "Multiple Choice" },
            new QuestionType { Id = 3, Name = "Free Text" }
        );
        modelBuilder.Entity<Survey>().HasData(
            new Survey
            {
                Id = 1,
                Title = "Example Survey",
                Description = "Built in sample survey to demonstrate functionality."
            }
        );
        modelBuilder.Entity<Question>().HasData(
            new Question
            {
                Id = 1,
                QuestionTypeId = 1,
                Text = "What is your favorite movie?",
                SurveyId = 1,
                Weight = 2f
            },
            new Question
            {
                Id = 2,
                QuestionTypeId = 2,
                Text = "Which of these foods would be included in your last meal?",
                SurveyId = 1,
                Weight = 1f
            },
            new Question
            {
                Id = 3,
                QuestionTypeId = 1,
                Text = "Who is your favorite member of the Wu-Tang Clan?",
                SurveyId = 1,
                Weight = 0.5f
            },
            new Question
            {
                Id = 4,
                QuestionTypeId = 3,
                Text = "How would you achieve world peace in 50 words or less?",
                SurveyId = 1,
                Weight = 1f
            }
        );
        modelBuilder.Entity<Answer>().HasData(
            new Answer
            {
                Id = 1,
                QuestionId = 1,
                Text = "Airplane!",
                Score = 8
            },
            new Answer
            {
                Id = 2,
                QuestionId = 1,
                Text = "Pulp Fiction",
                Score = 5
            },
            new Answer
            {
                Id = 3,
                QuestionId = 1,
                Text = "Fear and Loathing in Las Vegas",
                Score = 7
            },
            new Answer
            {
                Id = 4,
                QuestionId = 1,
                Text = "Empire Records",
                Score = 10
            },
            new Answer
            {
                Id = 5,
                QuestionId = 2,
                Text = "Ice Cream",
                Score = 4
            },
            new Answer
            {
                Id = 6,
                QuestionId = 2,
                Text = "Fried Chicken",
                Score = 6
            },
            new Answer
            {
                Id = 7,
                QuestionId = 2,
                Text = "Ribeye Steak",
                Score = 10
            },
            new Answer
            {
                Id = 8,
                QuestionId = 2,
                Text = "Other",
                Score = 0
            },
            new Answer
            {
                Id = 9,
                QuestionId = 3,
                Text = "Method Man",
                Score = 4
            },
            new Answer
            {
                Id = 10,
                QuestionId = 3,
                Text = "Inspectah Deck",
                Score = 8
            },
            new Answer
            {
                Id = 11,
                QuestionId = 3,
                Text = "GZA",
                Score = 10
            },
            new Answer
            {
                Id = 12,
                QuestionId = 3,
                Text = "Wu-Tang is for the children",
                Score = 10
            }
        );
    }
}
