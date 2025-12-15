using SurveyTool.Data;
using SurveyTool.Models;

namespace SurveyTool.Routes;

public static class SurveyRoutes
{
    public static RouteGroupBuilder MapSurveyRoutes(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/surveys");

        group.MapGet("/", async (ISurveyRepository surveyRepository) =>
        {
            try
            {
                var surveys = await surveyRepository.GetSurveys();
                return Results.Ok(surveys);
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
                var survey = await surveyRepository.GetSurveyById(id);
                if (survey is null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(survey);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return Results.Problem();
            }
        });

        group.MapPost("/", async (Survey survey, ISurveyRepository surveyRepository) =>
        {
            try
            {
                var newSurvey = await surveyRepository.AddSurvey(survey);
                return Results.Ok(newSurvey);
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
                bool deleted = await surveyRepository.DeleteSurvey(id);
                return deleted ? Results.NoContent() : Results.NotFound();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return Results.Problem();
            }
        });

        group.MapPut("/{id}", async (Survey survey, ISurveyRepository surveyRepository) =>
        {
            try
            {
                var updatedSurvey = await surveyRepository.UpdateSurvey(survey);
                return Results.Ok(updatedSurvey);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return Results.Problem();
            }
        });
        group.MapGet("/{id}/score", async (int id, ISurveyRepository surveyRepository) =>
        {
            try
            {
                var surveyScore = await surveyRepository.GetSurveyScore(id);
                if (surveyScore is null)
                {
                    return Results.NotFound();
                }
                
                return Results.Ok(surveyScore);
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
