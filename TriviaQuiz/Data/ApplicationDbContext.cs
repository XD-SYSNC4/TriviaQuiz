using Microsoft.EntityFrameworkCore;
using TriviaQuiz.Models;

namespace TriviaQuiz.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        public DbSet<Quiz> General { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Quiz>().HasData(
                new Quiz { Id = 1, Question = "What is the Capital of Nigeria?", Answer = "Abuja", OptionA = "Abuja", OptionB = "Lagos", OptionC = "Ekiti", OptionD = "Abia" },
                new Quiz { Id = 2, Question = "Who is the President of Nigeria", Answer = "Bola Ahmed Tinubu", OptionA = "Peter Obi", OptionB = "Goodluck Jonathan", OptionC = "Bola Ahmedd Tinubu", OptionD = "Muhammadu Buhari" },
                new Quiz { Id = 3, Question = "WHhat do plants breathe in and humans breathe out?", Answer = "Carbon Dioxide", OptionA = "Carbon Dioxide", OptionB = "Oxygen", OptionC = "Hydrogen", OptionD = "Nitrogen"},
                new Quiz { Id = 4, Question = "What do you get when you mix red and white?", Answer = "Pink", OptionA = "Orange", OptionB = "Pink", OptionC = "Yellow", OptionD = "Blue"},
                new Quiz { Id = 5, Question = "What is H202 commonly known as?", Answer = "Hydrogen Peroxide", OptionA = "Water", OptionB = "Laughing Gas", OptionC = "Hydogen Peroxide", OptionD = "Hydrogen Oxide"},
                new Quiz { Id = 6, Question = "What fruit is known for keeping the doctor away if eaten once a day?", Answer = "Apple", OptionA = "Apple", OptionB = "Pineapple", OptionC = "Orange", OptionD = "Banana"},
                new Quiz { Id = 7, Question = "How many hours are there in 3 days?", Answer = "72 hours", OptionA = "48 hours", OptionB = "76 hours", OptionC  = "46 hours", OptionD = "72 hours"},
                new Quiz { Id = 8, Question = "How many weeks are in a year?", Answer = "52 weeks", OptionA = "50 weeks", OptionB = "51 weeks", OptionC = "52 weeks", OptionD = "53 weeks" },
                new Quiz { Id = 9, Question = "Which of the following colours is not a primary colour?", Answer = "Purple", OptionA = "Red", OptionB = "Purple", OptionC = "Blue", OptionD = "Yellow"},
                new Quiz { Id = 10, Question = "Which of these is not a Programming Language?", Answer = "Mac", OptionA = "Mac", OptionB = "C#", OptionC = "Java", OptionD = "Go"},
                new Quiz { Id = 11, Question = "How manyt colours does the rainbow have?", Answer = "7", OptionA = "6", OptionB = "7", OptionC = "5", OptionD = "8"}

                );
        }
    }


}
