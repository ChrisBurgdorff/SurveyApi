using SurveyTool.Models;

namespace SurveyTool.Data;

public interface ISurveyRepository
{
    public Task<ICollection<Survey>> GetSurveys();
    public Task<Survey?> GetSurveyById(int id);
    public Task<Survey> AddSurvey(Survey survey);
    public Task<Survey?> UpdateSurvey(Survey survey);
    public Task<bool> DeleteSurvey(int id);
    public Task<float?> GetSurveyScore(int id);
    public Task<ICollection<Question>> GetQuestions();
    public Task<Question?> GetQuestionById(int id);
    public Task<Question> AddQuestion(Question question);
    public Task<Question?> UpdateQuestion(Question question);
    public Task<bool> DeleteQuestion(int id);
    public Task<ICollection<Response>> GetResponses();
    public Task<Response?> GetResponseById(int id);
    public Task<Response> AddResponse(Response response);
}
