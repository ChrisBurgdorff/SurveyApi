BEGIN TRANSACTION;
CREATE TABLE IF NOT EXISTS "Answers" (
	"Id"	INTEGER NOT NULL,
	"Text"	TEXT NOT NULL,
	"QuestionId"	INTEGER NOT NULL,
	"Score"	REAL,
	CONSTRAINT "PK_Answers" PRIMARY KEY("Id" AUTOINCREMENT),
	CONSTRAINT "FK_Answers_Questions_QuestionId" FOREIGN KEY("QuestionId") REFERENCES "Questions"("Id") ON DELETE CASCADE
);
CREATE TABLE IF NOT EXISTS "QuestionTypes" (
	"Id"	INTEGER NOT NULL,
	"Name"	TEXT NOT NULL,
	CONSTRAINT "PK_QuestionTypes" PRIMARY KEY("Id" AUTOINCREMENT)
);
CREATE TABLE IF NOT EXISTS "Questions" (
	"Id"	INTEGER NOT NULL,
	"QuestionTypeId"	INTEGER NOT NULL,
	"Text"	TEXT NOT NULL,
	"Weight"	REAL,
	"SurveyId"	INTEGER NOT NULL,
	CONSTRAINT "PK_Questions" PRIMARY KEY("Id" AUTOINCREMENT),
	CONSTRAINT "FK_Questions_QuestionTypes_QuestionTypeId" FOREIGN KEY("QuestionTypeId") REFERENCES "QuestionTypes"("Id") ON DELETE CASCADE,
	CONSTRAINT "FK_Questions_Surveys_SurveyId" FOREIGN KEY("SurveyId") REFERENCES "Surveys"("Id") ON DELETE CASCADE
);
CREATE TABLE IF NOT EXISTS "Responses" (
	"Id"	INTEGER NOT NULL,
	"AnswerId"	INTEGER,
	"QuestionId"	INTEGER NOT NULL,
	"Text"	TEXT,
	CONSTRAINT "PK_Responses" PRIMARY KEY("Id" AUTOINCREMENT),
	CONSTRAINT "FK_Responses_Answers_AnswerId" FOREIGN KEY("AnswerId") REFERENCES "Answers"("Id"),
	CONSTRAINT "FK_Responses_Questions_QuestionId" FOREIGN KEY("QuestionId") REFERENCES "Questions"("Id") ON DELETE CASCADE
);
CREATE TABLE IF NOT EXISTS "Surveys" (
	"Id"	INTEGER NOT NULL,
	"Title"	TEXT NOT NULL,
	"Description"	TEXT NOT NULL,
	CONSTRAINT "PK_Surveys" PRIMARY KEY("Id" AUTOINCREMENT)
);
INSERT INTO "Answers" VALUES (1,'Airplane!',1,8.0);
INSERT INTO "Answers" VALUES (2,'Pulp Fiction',1,5.0);
INSERT INTO "Answers" VALUES (3,'Fear and Loathing in Las Vegas',1,7.0);
INSERT INTO "Answers" VALUES (4,'Empire Records',1,10.0);
INSERT INTO "Answers" VALUES (5,'Ice Cream',2,4.0);
INSERT INTO "Answers" VALUES (6,'Fried Chicken',2,6.0);
INSERT INTO "Answers" VALUES (7,'Ribeye Steak',2,10.0);
INSERT INTO "Answers" VALUES (8,'Other',2,0.0);
INSERT INTO "Answers" VALUES (9,'Method Man',3,4.0);
INSERT INTO "Answers" VALUES (10,'Inspectah Deck',3,8.0);
INSERT INTO "Answers" VALUES (11,'GZA',3,10.0);
INSERT INTO "Answers" VALUES (12,'Wu-Tang is for the children',3,10.0);
INSERT INTO "QuestionTypes" VALUES (1,'Single Choice');
INSERT INTO "QuestionTypes" VALUES (2,'Multiple Choice');
INSERT INTO "QuestionTypes" VALUES (3,'Free Text');
INSERT INTO "Questions" VALUES (1,1,'What is your favorite movie?',2.0,1);
INSERT INTO "Questions" VALUES (2,2,'Which of these foods would be included in your last meal?',1.0,1);
INSERT INTO "Questions" VALUES (3,1,'Who is your favorite member of the Wu-Tang Clan?',0.5,1);
INSERT INTO "Questions" VALUES (4,3,'How would you achieve world peace in 50 words or less?',1.0,1);
INSERT INTO "Surveys" VALUES (1,'Example Survey','Built in sample survey to demonstrate functionality.');
CREATE INDEX IF NOT EXISTS "IX_Answers_QuestionId" ON "Answers" (
	"QuestionId"
);
CREATE INDEX IF NOT EXISTS "IX_Questions_QuestionTypeId" ON "Questions" (
	"QuestionTypeId"
);
CREATE INDEX IF NOT EXISTS "IX_Questions_SurveyId" ON "Questions" (
	"SurveyId"
);
CREATE INDEX IF NOT EXISTS "IX_Responses_AnswerId" ON "Responses" (
	"AnswerId"
);
CREATE INDEX IF NOT EXISTS "IX_Responses_QuestionId" ON "Responses" (
	"QuestionId"
);
COMMIT;
