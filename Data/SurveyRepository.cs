using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using SurveyTool.Models;
using System.Linq;

namespace SurveyTool.Data;

public class SurveyRepository : ISurveyRepository
{
    private readonly SurveyDbContext _context;
    public SurveyRepository(SurveyDbContext context)
    {
        _context = context;
    }
    #region Survey Routes
    public async Task<ICollection<Survey>> GetSurveys()
    {
        return await _context.Surveys.Include(s => s.Questions).ThenInclude(q => q.Answers).ToListAsync();
    }
    public async Task<Survey?> GetSurveyById(int id)
    {
        return await _context.Surveys.Include(s => s.Questions).ThenInclude(q => q.Answers).FirstOrDefaultAsync(s => s.Id == id);
    }
    public async Task<Survey> AddSurvey(Survey survey)
    {
        await _context.Surveys.AddAsync(survey);
        await _context.SaveChangesAsync();
        return survey;
    }
    public async Task<Survey?> UpdateSurvey(Survey survey)
    {
        var surveyToUpdate = await _context.Surveys.FindAsync(survey.Id);
        if (surveyToUpdate is null)
            return null;

        surveyToUpdate.Title = survey.Title;
        surveyToUpdate.Description = survey.Description;
        await _context.SaveChangesAsync();
        return survey;
    }
    public async Task<bool> DeleteSurvey(int id)
    {
        var surveyToDelete = await _context.Surveys.FirstOrDefaultAsync(q => q.Id == id);
        if (surveyToDelete is null)
            return false;

        _context.Surveys.Remove(surveyToDelete);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<float?> GetSurveyScore(int id)
    {
        var survey = await _context.Surveys.Include(s => s.Questions).ThenInclude(q => q.Responses).ThenInclude(r => r.Answer).FirstOrDefaultAsync(s => s.Id == id);
        if (survey is null)
            return null;

        return survey.FinalScore();
    }
    #endregion
    #region Question Routes
    public async Task<ICollection<Question>> GetQuestions()
    {
        return await _context.Questions.Include(q => q.Answers).ToListAsync();
    }
    public async Task<Question?> GetQuestionById(int id)
    {
        return await _context.Questions.Include(q => q.Answers).FirstOrDefaultAsync(q => q.Id == id);
    }
    public async Task<Question> AddQuestion(Question question)
    {
        await _context.Questions.AddAsync(question);
        await _context.SaveChangesAsync();
        return question;
    }
    public async Task<Question?> UpdateQuestion(Question question)
    {
        var questionToUpdate = _context.Questions.FirstOrDefault(q => q.Id == question.Id);
        if (questionToUpdate is null)
            return null;

        questionToUpdate.Text = question.Text;
        await _context.SaveChangesAsync();
        return question;
    }
    public async Task<bool> DeleteQuestion(int id)
    {
        var questionToDelete = await _context.Questions.FirstOrDefaultAsync(q => q.Id == id);
        if (questionToDelete is null)
            return false;

        _context.Questions.Remove(questionToDelete);
        await _context.SaveChangesAsync();
        return true;
    }
    #endregion
    #region Response Routes
    public async Task<ICollection<Response>> GetResponses()
    {
        return await _context.Responses.ToListAsync();
    }
    public async Task<Response?> GetResponseById(int id)
    {
        return await _context.Responses.FirstOrDefaultAsync(q => q.Id == id);
    }
    public async Task<Response> AddResponse(Response response)
    {
        await _context.Responses.AddAsync(response);
        await _context.SaveChangesAsync();
        return response;
    }
    #endregion
}
