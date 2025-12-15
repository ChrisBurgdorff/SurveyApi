using SurveyTool.Data;
using SurveyTool.Models;

namespace SurveyTool.Routes;

public static class ResponseRoutes
{
    public static RouteGroupBuilder MapResponseRoutes(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/responses");

        group.MapGet("/", async (ISurveyRepository surveyRepository) =>
        {
            try
            {
                var responses = await surveyRepository.GetResponses();
                return Results.Ok(responses);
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
                var response = await surveyRepository.GetResponseById(id);
                if (response is null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return Results.Problem();
            }
        });

        group.MapPost("/", async (Response response, ISurveyRepository surveyRepository) =>
        {
            try
            {
                var newResponse = await surveyRepository.AddResponse(response);
                return Results.Ok(newResponse);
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
