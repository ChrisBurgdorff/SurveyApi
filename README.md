# Survey API

## Description

This project is a REST API for a survey management tool. Users/Clients can create or edit surveys, questions, or answers, and submit responses to the questions.

## Tech Stack

The API is built using .NET 9 Minimal API's, Entity Framework Core 9, and an In Memory Database.

## Scoring

Each Answer has an associated **score** (1 - 10), and each Question has an associated **Weight** (standard is 1). So if you wanted a question to be worth twice as much as normal, you'd give it a weight of *2*. After responses are submitted, you can get your score by making a request to */api/surveys/{id}/score*

## Data Models

![ERD Diagram](surveydb.png)

## Running/Testing

Run the project from Visual Studio or from the terminal with `dotnet run`. That will pull up the Swagger page and you can test the endpoints from there.

To "submit" a survey, send POST requests to the */api/response* route with the following schema:

```json
{
  "questionId": 12,
  "answerId": 4,
  "text": "Empire Records"
}
```

## Next Steps

If this were a real project, here's what I'd recommend next:

- Add unit testing
- Add authentication
- Clarify what score is meant to signify
- Create a frontend