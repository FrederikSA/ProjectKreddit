using Microsoft.EntityFrameworkCore;
using System.Text.Json;

using Data;
using Shared.Model;

namespace Service;

public class DataService
{
    private PostContext db { get; }

    public DataService(PostContext db) {
        this.db = db;
    }

    /// <summary>
    /// Seeder noget nyt data i databasen hvis det er nødvendigt.
    /// </summary>
    public void SeedData()
{  
    if (!db.Posts.Any())
    {
        var post1 = new Post
        {
            Title = "Klassen",
            Content = "Dette er en test",
            Author = "Fred",
            Date = DateTime.UtcNow,
            UpVotes = 3,
            DownVotes = 1,
            Comments = new List<Comment>
            {
                new Comment { Text = "Dette er en kommentar", Author = "Fred", Date = DateTime.UtcNow, UpVotes = 1, DownVotes = 0 },
                new Comment { Text = "Dette er en test", Author = "Carl", Date = DateTime.UtcNow, UpVotes = 0, DownVotes = 0 }
            }
        };

        var post2 = new Post
        {
            Title = "Arbejde",
            Content = "Hvordan holder I motivationen oppe, når projekterne bliver tunge?",
            Author = "Carl",
            Date = DateTime.UtcNow.AddDays(-1),
            UpVotes = 2,
            DownVotes = 0,
            Comments = new List<Comment>
            {
                new Comment { Text = "Jeg tager pauser og hører musik imens jeg koder!", Author = "Sarah", Date = DateTime.UtcNow.AddHours(-2), UpVotes = 2, DownVotes = 0 },
                new Comment { Text = "Kaffe. Altid kaffe ☕", Author = "Fred", Date = DateTime.UtcNow.AddHours(-1), UpVotes = 5, DownVotes = 0 }
            }
        };

        var post3 = new Post
        {
            Title = "Weekend planer",
            Content = "Hvad laver I i weekenden? Jeg overvejer at tage i biografen og se Dune 2.",
            Author = "Sarah",
            Date = DateTime.UtcNow.AddDays(-2),
            UpVotes = 7,
            DownVotes = 0,
            Comments = new List<Comment>
            {
                new Comment { Text = "Den film er vildt flot filmet, du bliver ikke skuffet!", Author = "Carl", Date = DateTime.UtcNow.AddDays(-2).AddHours(5), UpVotes = 4, DownVotes = 0 },
                new Comment { Text = "Jeg skal ud og løbe en tur, men overvejer også bio 🎬", Author = "Fred", Date = DateTime.UtcNow.AddDays(-2).AddHours(6), UpVotes = 1, DownVotes = 0 }
            }
        };

        var post4 = new Post
        {
            Title = "Blazor komponenter",
            Content = "Er der nogen der ved, hvordan man bedst strukturerer CSS pr. komponent i Blazor?",
            Author = "Anna",
            Date = DateTime.UtcNow.AddDays(-3),
            UpVotes = 10,
            DownVotes = 1,
            Comments = new List<Comment>
            {
                new Comment { Text = "Ja! Brug .razor.css-filer, så scoper Blazor stilen automatisk. Se https://learn.microsoft.com/en-us/aspnet/core/blazor/components/css-isolation", Author = "Fred", Date = DateTime.UtcNow.AddDays(-3).AddHours(3), UpVotes = 6, DownVotes = 0 },
                new Comment { Text = "Tak! Det gjorde min kode meget pænere 💅", Author = "Anna", Date = DateTime.UtcNow.AddDays(-3).AddHours(4), UpVotes = 2, DownVotes = 0 }
            }
        };

        var post5 = new Post
        {
            Title = "C# spørgsmål",
            Content = "Hvad er forskellen på en struct og en class i C#?",
            Author = "Jonas",
            Date = DateTime.UtcNow.AddDays(-4),
            UpVotes = 8,
            DownVotes = 0,
            Comments = new List<Comment>
            {
                new Comment { Text = "Structs er value types, classes er reference types 👍", Author = "Carl", Date = DateTime.UtcNow.AddDays(-4).AddHours(2), UpVotes = 3, DownVotes = 0 },
                new Comment { Text = "Kort sagt: Structs lever på stacken, classes på heapen.", Author = "Sarah", Date = DateTime.UtcNow.AddDays(-4).AddHours(3), UpVotes = 4, DownVotes = 0 }
            }
        };

        var post6 = new Post
        {
            Title = "Madlavningstip",
            Content = "Nogen der har et godt bud på en hurtig aftensmad efter en lang studiedag?",
            Author = "Sarah",
            Date = DateTime.UtcNow.AddDays(-5),
            UpVotes = 5,
            DownVotes = 0,
            Comments = new List<Comment>
            {
                new Comment { Text = "Pasta med pesto og kylling – tager 15 minutter!", Author = "Fred", Date = DateTime.UtcNow.AddDays(-5).AddHours(1), UpVotes = 2, DownVotes = 0 },
                new Comment { Text = "Ramen med grøntsager, super nemt og billigt 🍜", Author = "Anna", Date = DateTime.UtcNow.AddDays(-5).AddHours(2), UpVotes = 1, DownVotes = 0 }
            }
        };

        var post7 = new Post
        {
            Title = "Git problemer",
            Content = "Jeg får fejlen 'fatal: not a git repository' — hvad gør jeg?",
            Author = "Fred",
            Date = DateTime.UtcNow.AddDays(-6),
            UpVotes = 3,
            DownVotes = 1,
            Comments = new List<Comment>
            {
                new Comment { Text = "Navigér til mappen med dit projekt, og kør 'git init' eller 'git status'.", Author = "Carl", Date = DateTime.UtcNow.AddDays(-6).AddHours(2), UpVotes = 2, DownVotes = 0 },
                new Comment { Text = "Hvis det stadig fejler, tjek om du står i en undermappe uden .git-mappe.", Author = "Jonas", Date = DateTime.UtcNow.AddDays(-6).AddHours(3), UpVotes = 1, DownVotes = 0 }
            }
        };

        var post8 = new Post
        {
            Title = "Eksamenstanker",
            Content = "Hvordan forbereder I jer bedst til eksamen i IT-arkitektur?",
            Author = "Carl",
            Date = DateTime.UtcNow.AddDays(-7),
            UpVotes = 12,
            DownVotes = 0,
            Comments = new List<Comment>
            {
                new Comment { Text = "Jeg laver flashcards og gennemgår UML og BPMN igen.", Author = "Sarah", Date = DateTime.UtcNow.AddDays(-7).AddHours(1), UpVotes = 3, DownVotes = 0 },
                new Comment { Text = "Vi lavede en mock-præsentation, det hjalp os meget!", Author = "Fred", Date = DateTime.UtcNow.AddDays(-7).AddHours(2), UpVotes = 4, DownVotes = 0 }
            }
        };

        var post9 = new Post
        {
            Title = "Nyt keyboard",
            Content = "Har nogen erfaring med mekaniske keyboards til programmering?",
            Author = "Jonas",
            Date = DateTime.UtcNow.AddDays(-8),
            UpVotes = 9,
            DownVotes = 0,
            Comments = new List<Comment>
            {
                new Comment { Text = "Keychron K2 – bedste investering jeg har gjort!", Author = "Anna", Date = DateTime.UtcNow.AddDays(-8).AddHours(3), UpVotes = 6, DownVotes = 0 },
                new Comment { Text = "Jeg bruger Logitech MX Keys, fantastisk tastefornemmelse.", Author = "Carl", Date = DateTime.UtcNow.AddDays(-8).AddHours(4), UpVotes = 3, DownVotes = 0 }
            }
        };

        var post10 = new Post
        {
            Title = "Træning og kodning",
            Content = "Hvordan får I tid til at træne når I studerer og koder så meget?",
            Author = "Anna",
            Date = DateTime.UtcNow.AddDays(-9),
            UpVotes = 4,
            DownVotes = 0,
            Comments = new List<Comment>
            {
                new Comment { Text = "Jeg løber om morgenen inden jeg sætter mig til PC’en 🏃‍♀️", Author = "Sarah", Date = DateTime.UtcNow.AddDays(-9).AddHours(2), UpVotes = 2, DownVotes = 0 },
                new Comment { Text = "Jeg træner i pauserne mellem moduler – små workouts virker!", Author = "Fred", Date = DateTime.UtcNow.AddDays(-9).AddHours(3), UpVotes = 1, DownVotes = 0 }
            }
        };
        
        var post11 = new Post
{
    Title = "AI i hverdagen",
    Content = "Hvordan bruger I AI-værktøjer i jeres studie eller arbejde? Jeg bruger ChatGPT til at forklare kode og brainstorme idéer.",
    Author = "Sarah",
    Date = DateTime.UtcNow.AddDays(-10),
    UpVotes = 15,
    DownVotes = 1,
    Comments = new List<Comment>
    {
        new Comment { Text = "Jeg bruger det til at debugge – det sparer mig mange timer.", Author = "Fred", Date = DateTime.UtcNow.AddDays(-10).AddHours(3), UpVotes = 3, DownVotes = 0 },
        new Comment { Text = "Skriver ofte mine første udkast til rapporter her, og så retter jeg bagefter.", Author = "Anna", Date = DateTime.UtcNow.AddDays(-10).AddHours(4), UpVotes = 2, DownVotes = 0 }
    }
};

var post12 = new Post
{
    Title = "Gruppeprojekter",
    Content = "Hvordan fordeler I arbejdet i jeres grupper? Vi har haft lidt udfordringer med at nogen laver mere end andre.",
    Author = "Carl",
    Date = DateTime.UtcNow.AddDays(-11),
    UpVotes = 9,
    DownVotes = 0,
    Comments = new List<Comment>
    {
        new Comment { Text = "Vi bruger Trello og aftaler faste deadlines.", Author = "Sarah", Date = DateTime.UtcNow.AddDays(-11).AddHours(1), UpVotes = 4, DownVotes = 0 },
        new Comment { Text = "En klar arbejdsfordeling og daglige check-ins hjælper os meget.", Author = "Fred", Date = DateTime.UtcNow.AddDays(-11).AddHours(2), UpVotes = 2, DownVotes = 0 }
    }
};

var post13 = new Post
{
    Title = "Min første webapp!",
    Content = "Jeg har lige deployet min første Blazor-app på Azure 🎉",
    Author = "Anna",
    Date = DateTime.UtcNow.AddDays(-12),
    UpVotes = 12,
    DownVotes = 0,
    Comments = new List<Comment>
    {
        new Comment { Text = "Tillykke! Hvilken database brugte du?", Author = "Carl", Date = DateTime.UtcNow.AddDays(-12).AddHours(2), UpVotes = 1, DownVotes = 0 },
        new Comment { Text = "Så fedt! Jeg kæmpede lidt med CORS sidst jeg prøvede.", Author = "Fred", Date = DateTime.UtcNow.AddDays(-12).AddHours(3), UpVotes = 1, DownVotes = 0 }
    }
};

var post14 = new Post
{
    Title = "Netværksfejl",
    Content = "Min app siger ‘Failed to fetch’. Jeg har prøvet alt – nogen idéer?",
    Author = "Fred",
    Date = DateTime.UtcNow.AddDays(-13),
    UpVotes = 3,
    DownVotes = 2,
    Comments = new List<Comment>
    {
        new Comment { Text = "Tjek CORS-indstillingerne på din API.", Author = "Anna", Date = DateTime.UtcNow.AddDays(-13).AddHours(2), UpVotes = 4, DownVotes = 0 },
        new Comment { Text = "Det var også min fejl engang — min baseURL manglede et ‘/’ i slutningen.", Author = "Carl", Date = DateTime.UtcNow.AddDays(-13).AddHours(3), UpVotes = 2, DownVotes = 0 }
    }
};

var post15 = new Post
{
    Title = "Dark mode design",
    Content = "Hvordan laver man bedst dark mode i Blazor? Skal jeg skifte CSS dynamisk eller bruge klasser?",
    Author = "Jonas",
    Date = DateTime.UtcNow.AddDays(-14),
    UpVotes = 7,
    DownVotes = 0,
    Comments = new List<Comment>
    {
        new Comment { Text = "Du kan toggles via CSS-klasse på <body> — super let løsning.", Author = "Sarah", Date = DateTime.UtcNow.AddDays(-14).AddHours(3), UpVotes = 2, DownVotes = 0 },
        new Comment { Text = "Hvis du vil gemme brugerens valg, så brug localStorage.", Author = "Fred", Date = DateTime.UtcNow.AddDays(-14).AddHours(4), UpVotes = 3, DownVotes = 0 }
    }
};

var post16 = new Post
{
    Title = "Git branch strategi",
    Content = "Hvordan håndterer I branches i jeres projekter? Vi roder lidt med merges.",
    Author = "Carl",
    Date = DateTime.UtcNow.AddDays(-15),
    UpVotes = 8,
    DownVotes = 1,
    Comments = new List<Comment>
    {
        new Comment { Text = "Brug feature branches og lav pull requests – det hjælper meget.", Author = "Anna", Date = DateTime.UtcNow.AddDays(-15).AddHours(1), UpVotes = 4, DownVotes = 0 },
        new Comment { Text = "Vi kører 'Git Flow' – master, develop, og feature-grene. Super struktureret.", Author = "Jonas", Date = DateTime.UtcNow.AddDays(-15).AddHours(2), UpVotes = 3, DownVotes = 0 }
    }
};

var post17 = new Post
{
    Title = "Frontend frameworks",
    Content = "Hvad synes I om React vs Blazor? Jeg overvejer at lære begge.",
    Author = "Fred",
    Date = DateTime.UtcNow.AddDays(-16),
    UpVotes = 10,
    DownVotes = 0,
    Comments = new List<Comment>
    {
        new Comment { Text = "React er stadig konge til UI, men Blazor bliver bedre og bedre.", Author = "Carl", Date = DateTime.UtcNow.AddDays(-16).AddHours(2), UpVotes = 2, DownVotes = 0 },
        new Comment { Text = "Jeg elsker at Blazor bruger C# overalt. Ingen JavaScript 😎", Author = "Sarah", Date = DateTime.UtcNow.AddDays(-16).AddHours(3), UpVotes = 5, DownVotes = 0 }
    }
};

var post18 = new Post
{
    Title = "Azure Storage",
    Content = "Jeg har lige uploadet filer til Azure Blob Storage. Det virker! 🔥",
    Author = "Anna",
    Date = DateTime.UtcNow.AddDays(-17),
    UpVotes = 11,
    DownVotes = 0,
    Comments = new List<Comment>
    {
        new Comment { Text = "Nice! Jeg bruger det også til at gemme billeder i mit projekt.", Author = "Jonas", Date = DateTime.UtcNow.AddDays(-17).AddHours(1), UpVotes = 3, DownVotes = 0 },
        new Comment { Text = "Husk at slette blobs du ikke bruger – det kan koste penge 😅", Author = "Carl", Date = DateTime.UtcNow.AddDays(-17).AddHours(2), UpVotes = 2, DownVotes = 0 }
    }
};

var post19 = new Post
{
    Title = "Kodning sent om aftenen",
    Content = "Er det kun mig der koder bedst efter kl. 22? Føler mig altid mest fokuseret der.",
    Author = "Sarah",
    Date = DateTime.UtcNow.AddDays(-18),
    UpVotes = 13,
    DownVotes = 1,
    Comments = new List<Comment>
    {
        new Comment { Text = "100%! Det er der ro og ingen mails 😅", Author = "Fred", Date = DateTime.UtcNow.AddDays(-18).AddHours(1), UpVotes = 4, DownVotes = 0 },
        new Comment { Text = "Jeg kan ikke – jeg falder i søvn over tastaturet 😂", Author = "Jonas", Date = DateTime.UtcNow.AddDays(-18).AddHours(2), UpVotes = 2, DownVotes = 0 }
    }
};

var post20 = new Post
{
    Title = "Docker for begyndere",
    Content = "Er der nogen der kan anbefale en simpel introduktion til Docker? Jeg fatter det stadig ikke helt 😅",
    Author = "Jonas",
    Date = DateTime.UtcNow.AddDays(-19),
    UpVotes = 14,
    DownVotes = 0,
    Comments = new List<Comment>
    {
        new Comment { Text = "Prøv denne: https://www.youtube.com/watch?v=fqMOX6JJhGo — den forklarer det genialt.", Author = "Carl", Date = DateTime.UtcNow.AddDays(-19).AddHours(2), UpVotes = 6, DownVotes = 0 },
        new Comment { Text = "Docker er fedt, men start med at forstå images vs containers først.", Author = "Fred", Date = DateTime.UtcNow.AddDays(-19).AddHours(3), UpVotes = 3, DownVotes = 0 }
    }
};

        db.Posts.AddRange(post1, post2, post3, post4, post5, post6, post7, post8, post9, post10, post11, post12, post13, post14, post15, post16, post17, post18, post19, post20);
        db.SaveChanges();
    }

        
        /* //Tildel brugere fred og bart til todos
        var fred = db.Users.FirstOrDefault(u => u.Name == "Fred");
        var bart = db.Users.FirstOrDefault(u => u.Name == "Bart");

        if (fred == null || bart == null)
        {
            fred ??= new User { Name = "Fred" };
            bart ??= new User { Name = "Bart" };

            db.Users.AddRange(fred, bart);
            db.SaveChanges();
        }
           
        var todo = db.Todos.FirstOrDefault();
        if (todo == null)
        {
            db.Todos.Add(new Todo { Titel = "Lave lektier", User = fred, Board = boards });
            db.Todos.Add(new Todo { Titel = "Lektie hjælp", User = bart, Board = boards });
            db.SaveChanges();
        }
        */
    }
    
    //Alt omkring posts
    public List<Post> GetPosts() {
        return db.Posts
            .Include(b => b.Comments)
            .OrderByDescending(p => p.Date)
            .Take(50)
            .ToList();
    }
    
    public Post? GetPost(int id)
    {
        var post = db.Posts
            .Include(c => c.Comments)
            .FirstOrDefault(c => c.PostId == id);

        if (post?.Comments != null)
        {
            post.Comments = post.Comments
                .OrderByDescending(c => c.Date)
                .ToList();
        }

        return post;
    }

    
    public Post CreatePost(string title, string content, string author)
    {
        var post = new Post
        {
            Title = title,
            Content = content,
            Author = author,
            Date = DateTime.UtcNow,
            UpVotes = 0,
            DownVotes = 0
        };

        db.Posts.Add(post);
        db.SaveChanges();
        return post;
    }

    
    
    //Alt omkring kommentarer
    public List<Comment> GetComments() {
        return db.Comments.Include(b => b.Post)
            .ToList();
    }
    
    public Comment? GetComment(int id) {
        return db.Comments
            .Include(c => c.Post)
            .FirstOrDefault(c => c.CommentId == id);
    }
    
    public Comment? GetCommentInPost(int postId, int commentId)
    {
        return db.Comments
            .Include(c => c.Post)
            .FirstOrDefault(c => c.CommentId == commentId && c.PostId == postId);
    }
    
    public Comment CreateComment(string text, string author, int postId)
    {
        var comment = new Comment
        {
            Text = text,
            Author = author,
            Date = DateTime.UtcNow,
            UpVotes = 0,
            DownVotes = 0,
            PostId = postId
        };

        db.Comments.Add(comment);
        db.SaveChanges();
        return comment;
    }
    
    // DataService til at Database gemmer ændringerne
    public void SaveChanges()
    {
        db.SaveChanges();
    }


}