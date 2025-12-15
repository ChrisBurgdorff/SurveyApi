namespace SurveyTool.Routes;

using global::SurveyTool.Data;
using global::SurveyTool.Models;

public static class QuestionRoutes
{
    public static RouteGroupBuilder MapQuestionRoutes(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/questions");

        group.MapGet("/", async (ISurveyRepository surveyRepository) =>
        {
            try
            {
                var questions = await surveyRepository.GetQuestions();
                return Results.Ok(questions);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return Results.Problem();
            }
        });

        group.MapGet("/{id}", async (int id, ISurveyRepository surveyRepository) =>
        {
            try
            {
                var question = await surveyRepository.GetQuestionById(id);
                if (question is null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(question);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return Results.Problem();
            }
        });

        group.MapPost("/", async (Question question, ISurveyRepository surveyRepository) =>
        {
            try
            {
                var newQuestion = await surveyRepository.AddQuestion(question);
                return Results.Ok(newQuestion);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return Results.Problem();
            }
        });

        group.MapDelete("/{id}", async (int id, ISurveyRepository surveyRepository) =>
        {
            try
            {
                bool deleted = await surveyRepository.DeleteQuestion(id);
                return deleted ? Results.NoContent() : Results.NotFound();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return Results.Problem();
            }
        });

        group.MapPut("/{id}", async (Question question, ISurveyRepository surveyRepository) =>
        {
            try
            {
                var updatedQuestion = await surveyRepository.UpdateQuestion(question);
                return Results.Ok(updatedQuestion);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return Results.Problem();
            }
        });

        return group;
    }
}

