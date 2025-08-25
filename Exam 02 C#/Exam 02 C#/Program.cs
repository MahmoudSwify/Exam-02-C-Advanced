#nullable enable
using System;
using System.Collections.Generic;

namespace ExamSystem
{
    #region Answer Record
    public record Answer(int AnswerId, string AnswerText)
    {
        public override string ToString() => $"{AnswerId}. {AnswerText}";
    }
    #endregion

    #region Abstract Question Class
    public abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public List<Answer> Answers { get; set; }
        public int RightAnswerId { get; set; }

        protected Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
            Answers = new List<Answer>();
        }

        public abstract void Display();
    }
    #endregion

    #region True/False Question
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, int mark)
            : base(header, body, mark)
        {
            Answers.Add(new Answer(1, "True"));
            Answers.Add(new Answer(2, "False"));
        }

        public override void Display()
        {
            Console.WriteLine($"{Header} - {Body} ({Mark} Marks)");
            // Example Output: Q1 - Is C# an OOP language? (5 Marks)
            foreach (var ans in Answers)
            {
                Console.WriteLine(ans);
                // Example Output:
                // 1. True
                // 2. False
            }
        }
    }
    #endregion

    #region MCQ Question
    public class MCQQuestion : Question
    {
        public MCQQuestion(string header, string body, int mark)
            : base(header, body, mark) { }

        public override void Display()
        {
            Console.WriteLine($"{Header} - {Body} ({Mark} Marks)");
            // Example Output: Q2 - Which is a value type? (5 Marks)
            foreach (var ans in Answers)
            {
                Console.WriteLine(ans);
                // Example Output:
                // 1. Class
                // 2. Struct
                // 3. Interface
            }
        }
    }
    #endregion

    #region Abstract Exam Class
    public abstract class Exam
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public List<Question> Questions { get; set; }

        protected Exam(int time, int numQuestions)
        {
            Time = time;
            NumberOfQuestions = numQuestions;
            Questions = new List<Question>();
        }

        public abstract void ShowExam();
    }
    #endregion

    #region Final Exam Class
    public class FinalExam : Exam
    {
        public FinalExam(int time, int numQuestions) : base(time, numQuestions) { }

        public override void ShowExam()
        {
            Console.WriteLine("\n=== Final Exam ===");
            // Example Output: === Final Exam ===
            int totalMarks = 0;

            foreach (var q in Questions)
            {
                q.Display();
                Console.WriteLine();
                totalMarks += q.Mark;
            }
            Console.WriteLine($"Total Grade: {totalMarks}");
            // Example Output: Total Grade: 10
        }
    }
    #endregion

    #region Practical Exam Class
    public class PracticalExam : Exam
    {
        public PracticalExam(int time, int numQuestions) : base(time, numQuestions) { }

        public override void ShowExam()
        {
            Console.WriteLine("\n=== Practical Exam ===");
            // Example Output: === Practical Exam ===
            foreach (var q in Questions)
            {
                q.Display();
                Console.WriteLine($"Correct Answer: {q.RightAnswerId}");
                // Example Output: Correct Answer: 2.
                Console.WriteLine();
            }
        }
    }
    #endregion

    #region Subject Class
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam? Exam { get; set; }

        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
        }

        public void CreateExam(Exam exam) => Exam = exam;

        public override string ToString() => $"Subject: {SubjectName}, ID: {SubjectId}";
    }
    #endregion

    #region Main Program
    class Program
    {
        static void Main()
        {
            // =  INPUT PHASE =
            string subjectName = ReadString("Enter Subject Name (Example: Math, Science, OOP): ");
            int examType = ReadInt("Enter Exam Type (1 for Final, 2 for Practical): ", 1, 2);
            int time = ReadInt("Enter Exam Time in minutes (Example: 60): ", 1, 300);
            int numQuestions = ReadInt("Enter Number of Questions (Example: 1, 2, 3): ", 1, 10);

            Subject subject = new(1, subjectName);

            Exam exam = examType switch
            {
                1 => new FinalExam(time, numQuestions),
                2 => new PracticalExam(time, numQuestions),
                _ => throw new InvalidOperationException("Invalid Exam Type")
            };

            for (int i = 0; i < numQuestions; i++)
            {
                Console.WriteLine($"\nQuestion {i + 1} of {numQuestions}");
                int qType = ReadInt("Enter Question Type (1 for True/False, 2 for MCQ): ", 1, 2);

                string header = ReadString($"Enter Question Header (Example: Q{i + 1}): ");
                string body = ReadString("Enter Question Body (Example: Is C# an OOP language?): ");
                int mark = ReadInt("Enter Question Mark (Example: 1 or 2 or 3): ", 1, 10);

                Question question = qType switch
                {
                    1 => new TrueFalseQuestion(header, body, mark),
                    2 => new MCQQuestion(header, body, mark),
                    _ => throw new InvalidOperationException("Invalid Question Type")
                };

                if (qType == 2)
                {
                    int numAnswers = ReadInt("Enter number of answers (Example: 3): ", 2, 10);
                    for (int j = 0; j < numAnswers; j++)
                    {
                        string answerText = ReadString($"Enter Answer {j + 1}: ");
                        question.Answers.Add(new Answer(j + 1, answerText));
                    }
                }

                question.RightAnswerId = ReadInt("Enter Correct Answer ID: ", 1, question.Answers.Count);
                exam.Questions.Add(question);
            }

            subject.CreateExam(exam);

            Console.WriteLine($"\n{subject}");
            // Example Output: Subject: OOP, ID: 1
            Console.WriteLine($"Exam Time: {exam.Time} minutes, Questions: {exam.NumberOfQuestions}");
            // Example Output: Exam Time: 60 minutes, Questions: 2
            exam.ShowExam();

            /*
            = FULL OUTPUT EXAMPLE =
            Subject: OOP, ID: 1
            Exam Time: 60 minutes, Questions: 2

            == Final Exam =
            Q1 - Is C# an OOP language? (5 Marks)
            1. True
            2. False.

            Q2 - Which is a value type? (5 Marks)
            1. Class
            2. Struct.
            3. Interface.

            Total Grade: 10
            */
        }

        #region Helper Methods
        static int ReadInt(string message, int min, int max)
        {
            int value;
            do
            {
                Console.Write(message);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out value) && value >= min && value <= max)
                    break;
                Console.WriteLine($"Invalid input! Please enter a number between {min} and {max}.");
            } while (true);
            return value;
        }

        static string ReadString(string message)
        {
            string? input;
            do
            {
                Console.Write(message);
                input = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(input));
            return input;
        }
        #endregion
    }
    #endregion
}
