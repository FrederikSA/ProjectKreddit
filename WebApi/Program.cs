using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.Json;
using Service;
using Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Model;

var builder = WebApplication.CreateBuilder(args);

// CORS
var AllowSomeStuff = "_AllowSomeStuff";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: AllowSomeStuff, policy => {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// DbContext via DI
builder.Services.AddDbContext<PostContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ContextSQLite")));

// DataService
builder.Services.AddScoped<DataService>();

// Dette kode kan bruges til at fjerne "cykler" i JSON objekterne.
builder.Services.Configure<JsonOptions>(options =>
{
    // Her kan man fjerne fejl der opstår, når man returnerer JSON med objekter,
    // der refererer til hinanden i en cykel.
    // (altså dobbelrettede associeringer)
    options.SerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

var app = builder.Build();

// Seed
using (var scope = app.Services.CreateScope())
{
    var dataService = scope.ServiceProvider.GetRequiredService<DataService>();
    dataService.SeedData();
}

app.UseRouting();

app.UseCors(AllowSomeStuff);

// Middleware – JSON content type
app.Use(async (context, next) =>
{
    context.Response.ContentType = "application/json; charset=utf-8";
    await next(context);
});

// Endpoints
app.MapGet("/", (DataService service) => new { message = "Hello World!" });


//Alt omkring posts
app.MapGet("/api/posts", (DataService service) =>
{
    return service.GetPosts().Select(b => new {
        b.PostId,
        b.Author,
        b.Title,
        b.Content,
        b.Date,
        b.UpVotes,
        b.DownVotes,
        comments = b.Comments.Select(t => new {
            t.CommentId,
            t.Author,
            t.Text,
            t.Date,
            t.UpVotes,
            t.DownVotes
        })
    });
});

app.MapGet("/api/posts/{id}", (DataService service, int id) =>
{
    var post = service.GetPost(id);
    if (post == null)
        return Results.NotFound(new { message = "Post not found" });

    return Results.Ok(new {
        post.PostId,
        post.Author,
        post.Title,
        post.Content,
        post.Date,
        post.UpVotes,
        post.DownVotes,
        comments = post.Comments.Select(t => new {
            t.CommentId,
            t.Author,
            t.Text,
            t.Date,
            t.UpVotes,
            t.DownVotes
        })
    });
});


app.MapPut("/api/posts/{id}/upvote", (DataService service, int id) =>
{
    var post = service.GetPost(id);
    if (post == null)
        return Results.NotFound(new { message = "Post not found" });

    post.UpVotes += 1;
    service.SaveChanges();

    return Results.Ok(new {
        post.PostId,
        post.Author,
        post.Title,
        post.Content,
        post.Date,
        post.UpVotes,
        post.DownVotes
    });
});

app.MapPut("/api/posts/{id}/downvote", (DataService service, int id) =>
{
    var post = service.GetPost(id);
    if (post == null)
        return Results.NotFound(new { message = "Post not found" });

    post.DownVotes += 1;
    service.SaveChanges();

    return Results.Ok(new {
        post.PostId,
        post.Author,
        post.Title,
        post.Content,
        post.Date,
        post.UpVotes,
        post.DownVotes
    });
});

app.MapPost("/api/posts", (DataService service, NewPost data) =>
{
    var post = service.CreatePost(data.Title, data.Content, data.Author);
    return Results.Ok(post);
});



//Alt omkring kommentarer
app.MapGet("/api/comments", (DataService service) =>
{
    return service.GetComments().Select(a => new
    {
        a.PostId, 
        a.CommentId, 
        a.Author, 
        a.Text, 
        a.Date, 
        a.UpVotes, 
        a.DownVotes
    });
});

app.MapGet("/api/comments/{id}", (DataService service, int id) =>
{
    var comment = service.GetComment(id);
    if (comment == null)
        return Results.NotFound(new { message = "Comment not found" });

    return Results.Ok(new {
        comment.PostId,
        comment.CommentId,
        comment.Author,
        comment.Text,
        comment.Date,
        comment.UpVotes,
        comment.DownVotes
    });
});

app.MapPut("/api/posts/{postid}/comments/{commentid}/upvote", (DataService service, int postid, int commentid) =>
{
    var comment = service.GetCommentInPost(postid, commentid);
    if (comment == null)
        return Results.NotFound(new { message = "Comment not found" });

    comment.UpVotes += 1;
    service.SaveChanges();

    return Results.Ok(new {
        comment.PostId,
        comment.CommentId,
        comment.Text,
        comment.Date,
        comment.UpVotes,
        comment.DownVotes
    });
});

app.MapPut("/api/posts/{postid}/comments/{commentid}/downvote", (DataService service, int postid, int commentid) =>
    {
        var comment = service.GetCommentInPost(postid, commentid);
        if (comment == null)
            return Results.NotFound(new { message = "Comment not found" });

        comment.DownVotes += 1;
        service.SaveChanges();

        return Results.Ok(new {
            comment.PostId,
            comment.CommentId,
            comment.Text,
            comment.Date,
            comment.UpVotes,
            comment.DownVotes
        });
    });

app.MapPost("/api/posts/{id}/comments", (DataService service, int id, NewComment data) =>
{
    var comment = service.CreateComment(data.Text, data.Author, id);
    return Results.Ok(comment);
});

app.Run();

record NewPost(string Title, string Content, string Author);
record NewComment(string Text, string Author);