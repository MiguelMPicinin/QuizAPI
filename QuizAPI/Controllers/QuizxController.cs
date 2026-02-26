using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace QuizAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizController : ControllerBase
    {
        private static readonly List<QuizQuestion> Questions = new List<QuizQuestion>
        {
            new QuizQuestion { Id = 1, QuestionText = "Qual é a capital do Brasil?", Options = new List<string> { "São Paulo", "Rio de Janeiro", "Brasília", "Salvador" }, CorrectAnswerIndex = 2 },
            new QuizQuestion { Id = 2, QuestionText = "Quem escreveu 'Dom Casmurro'?", Options = new List<string> { "José de Alencar", "Machado de Assis", "Carlos Drummond", "Clarice Lispector" }, CorrectAnswerIndex = 1 },
            new QuizQuestion { Id = 3, QuestionText = "Qual é o maior planeta do sistema solar?", Options = new List<string> { "Terra", "Júpiter", "Saturno", "Netuno" }, CorrectAnswerIndex = 1 },
            new QuizQuestion { Id = 4, QuestionText = "Em que ano o homem pisou na Lua?", Options = new List<string> { "1965", "1969", "1972", "1958" }, CorrectAnswerIndex = 1 },
            new QuizQuestion { Id = 5, QuestionText = "Qual é o elemento químico com símbolo 'O'?", Options = new List<string> { "Ouro", "Oxigênio", "Ósmio", "Ozônio" }, CorrectAnswerIndex = 1 }
        };

        // GET: api/quiz?amount=5
        [HttpGet]
        public IActionResult GetQuestions([FromQuery] int? amount)
        {
            int take = amount ?? Questions.Count;
            var qs = Questions.OrderBy(q => q.Id).Take(take).Select(q => new
            {
                q.Id,
                q.QuestionText,
                q.Options
                // Não enviamos a resposta correta
            });
            return Ok(qs);
        }

        // POST: api/quiz/check
        [HttpPost("check")]
        public IActionResult CheckAnswers([FromBody] List<UserAnswer> answers)
        {
            if (answers == null || answers.Count == 0)
                return BadRequest("Nenhuma resposta enviada.");

            int score = 0;
            foreach (var ans in answers)
            {
                var question = Questions.FirstOrDefault(q => q.Id == ans.QuestionId);
                if (question != null && question.CorrectAnswerIndex == ans.SelectedOptionIndex)
                    score++;
            }
            return Ok(new { Score = score, Total = answers.Count });
        }
    }

    public class QuizQuestion
    {
        public int Id { get; set; }
        public string QuestionText { get; set; }
        public List<string> Options { get; set; }
        public int CorrectAnswerIndex { get; set; }
    }

    public class UserAnswer
    {
        public int QuestionId { get; set; }
        public int SelectedOptionIndex { get; set; }
    }
}