using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BlogPostApp.Models;

namespace BlogPostApp.Controllers;

public class BlogController : Controller
{
    private static List<Post> _posts = new List<Post>
    {
        new Post { Id = 1, Title = "Sunshine", Content = "Boy oh boy where do I even begin. Lebron... honey, my pookie bear. I have loved you ever since I first laid eyes on you. The way you drive into the paint and strike fear into your enemies eyes. Your silky smooth touch around the rim, and that gorgeous jumpshot. I would do anything for you. I wish it were possible to freeze time so I would never have to watch you retire. You had a rough childhood, but you never gave up hope. You are even amazing off the court, you're a great husband and father, sometimes I even call you dad. I forvever dread and weep, thinking of the day you will one day retire. I would sacrifice my own life it were the only thing that could put a smile on your beautiful face. You have given me so much joy, and heartbreak over the years. I remember when you first left clevenland and its like my heart got broken into a million pieces. But a tear still fell from my right eye when I watched you win your first ring in miami, because deep down, my glorious king deserved it. I just wanted you to return home. Then allas, you did, my sweet baby boy came home and I rejoiced. 2015 was a hard year for us baby, but in 2016 you made history happen. You came back from 3-1 and I couldn't believe it. I was crying, bawling even, and I heard my glorious king exclaim these words, \"CLEVELAND, THIS IS FOR YOU!\" Not only have you changed the game of basketball and the world forever, but you've eternally changed my world. And now you're getting older, but still the goat, my goat. I love you pookie bear, my glorious king, Lebron James.☺️♥️🫶🏻", Author = "LeBron Raymone James" },
        new Post { Id = 2, Title = "My Baby", Content = "To my dearest, The moment our paths crossed was very unexpected, it honestly felt like a divine being finally tied us together. I was in a state where I believed I would not open up to anyone again soon, let alone step into a relationship. I am not the kind of person to date simply out of loneliness or just to say I am with someone. In fact, I had grown comfortable with solitude and had really disliked the idea of talking to someone again for hours with consistency. I loved having the freedom to do as I pleased and keeping all my time entirely to myself. I know I have said this many times before, but that first day of our project filming felt truly magical. I had my initial impressions of you back then, though they were surface-level since we were not yet close. Then came the hour we spent alone in that empty classroom. We started by talking about One Piece, which was the only common thing I knew we shared. I was even afraid of how to drag our conversation out, but it quickly branched out into so many other worlds and titles. I do not know how you felt, but as an introvert, sitting alone with someone I had never spoken to individually made me terribly shy. Yet, for some beautiful reason, the air between us also felt incredibly light. I had no hidden intentions during that conversation, but looking back, I am sure that was the exact moment a seed was planted between us. That day was quickly followed by our Airbnb trip for another filming. Once again, I arrived without any expectations. But the way we interacted there, naturally falling into step because our roles kept us together, began to change things. The random, quiet chitchats we shared slowly watered that seed. During that trip, our friend group playfully decided to start a daily streak with one another. The idea itself was not exclusive to you and me, but what it turned into certainly was. While I would just send random reels to everyone else to keep the streak alive without any real conversation, my exchanges with you were entirely different. With you, those daily notifications meant genuine and fun conversations. What began as a random circle idea became so much more. Days of talking turned into weeks, weeks bloomed into months. Every passing moment continued to reshape my impression of you until I finally realized I was actually falling for you. Fast forward to today, now that we are officially together, I still cannot fathom the fact that I am dating the most wonderful woman in the world. You are everything I could ever ask for. You are sweet, vibrant, and unafraid to express who you truly are. You carry such a warm love, and the way people around you treat you is a beautiful reflection of that very same love. You are caring, vocal, kind, honest, intelligent, dedicated, cute, and undeniably beautiful. Even this endless list of words falls short of capturing the incredible person you really are. Since I am just writing what pours from my heart right now, I am sure that this is only a fraction of everything I love about you. Who knew that the seed we unknowingly planted in that empty classroom would grow into something we would cherish forever? I am so grateful for everything we have built so far, and even in the future, I will keep looking back just to see how beautifully it bloomed. Remember that I am always here for you. I miss you so much, my baby. I love you.", Author = "Rey" }
    };

    public IActionResult Index()
    {
        return View(_posts);
    }

    public IActionResult Details(int id)
    {
        var post = _posts.FirstOrDefault(p => p.Id == id);

        if (post == null)
        {
            return NotFound();
        }

        return View(post);
    }
}
