using Microsoft.EntityFrameworkCore;
using MiniProjectEF;
using MiniProjectEF.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;
using var context = new AppDbContext();

// Huvudmeny i konsolen med färger, Full CRUD, Likes & Subscriptions
while (true)
{
    Console.Clear();
    PrintHeader("SOCIAL NETWORK — ENTITY FRAMEWORK CORE");

    PrintMenuOption("1", "Visa alla användare, profiler, inlägg, grupper, likes & följare", "(Read)");
    PrintMenuOption("2", "Skapa ny användare med profil", "(Create 1:1)");
    PrintMenuOption("3", "Skapa nytt inlägg för en användare", "(Create 1:N)");
    PrintMenuOption("4", "Lägg till användare i en grupp", "(Create N:M)");
    PrintMenuOption("5", "Gilla ett inlägg (Like)", "(Create N:M)");
    PrintMenuOption("6", "Prenumerera på en användare (Follow)", "(Create N:M)");
    PrintMenuOption("7", "Uppdatera användarens stad i profilen", "(Update)");
    PrintMenuOption("8", "Ta bort en användare", "(Delete)");
    Console.WriteLine();
    PrintMenuOption("0", "Avsluta programmet", "");

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("\n➤ Välj ett alternativ: ");
    Console.ResetColor();

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            ShowAllData(context);
            break;
        case "2":
            CreateUserWithProfile(context);
            break;
        case "3":
            CreatePost(context);
            break;
        case "4":
            AddUserToGroup(context);
            break;
        case "5":
            LikePost(context);
            break;
        case "6":
            FollowUser(context);
            break;
        case "7":
            UpdateUserCity(context);
            break;
        case "8":
            DeleteUser(context);
            break;
        case "0":
            PrintSuccess("\nTack och hej då!");
            return;
        default:
            PrintError("\nOgiltigt val, försök igen.");
            Pause();
            break;
    }
}

// READ: Hämtar användare med alla relationer (1:1, 1:N, N:M, Likes, Subscriptions)
static void ShowAllData(AppDbContext context)
{
    Console.Clear();
    PrintHeader("ALLA ANVÄNDARE & RELATIONER");

    var users = context.Users
        .Include(u => u.Profile)
        .Include(u => u.Posts)
            .ThenInclude(p => p.Likes)
                .ThenInclude(l => l.User)
        .Include(u => u.Groups)
        .Include(u => u.Followers)
            .ThenInclude(s => s.Follower)
        .Include(u => u.Following)
            .ThenInclude(s => s.FollowedUser)
        .ToList();

    if (!users.Any())
    {
        PrintError("Inga användare hittades i databasen.");
        Pause();
        return;
    }

    foreach (var user in users)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("┌──────────────────────────────────────────────────────────────");
        Console.Write($"│ ID: {user.Id} | ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"{user.Username} ");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"({user.Email})");

        // 1:1 Profil
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Profil (1:1): ");
        Console.ResetColor();
        Console.WriteLine($"Stad: {user.Profile?.City ?? "Ingen"} | Om mig: {user.Profile?.Bio ?? "Ingen"}");

        // 1:N Inlägg + Likes
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Inlägg (1:N): {user.Posts.Count} st");
        foreach (var post in user.Posts)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("│    ");
            Console.ForegroundColor = ConsoleColor.Gray;

            var likedBy = post.Likes.Any()
                ? $" (♥ {post.Likes.Count}: {string.Join(", ", post.Likes.Select(l => l.User.Username))})"
                : " (♥ 0)";

            Console.WriteLine($"• [{post.Id}] {post.Title}: {post.Content}{likedBy}");
        }

        // N:M Grupper
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("Grupper (N:M): ");
        Console.ResetColor();
        var groupNames = user.Groups.Any() ? string.Join(", ", user.Groups.Select(g => g.Name)) : "Inga grupper";
        Console.WriteLine(groupNames);

        // N:M Prenumerationer (Följare / Följer)
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write("Prenumerationer: ");
        Console.ResetColor();
        var followingNames = user.Following.Any()
            ? string.Join(", ", user.Following.Select(f => f.FollowedUser.Username))
            : "Ingen";
        Console.WriteLine($"Följare: {user.Followers.Count} | Följer: {followingNames}");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("└──────────────────────────────────────────────────────────────\n");
        Console.ResetColor();
    }

    Pause();
}

// CREATE (1:1): Skapar en ny användare och tillhörande profil
static void CreateUserWithProfile(AppDbContext context)
{
    Console.Clear();
    PrintHeader("SKAPA NY ANVÄNDARE + PROFIL (1:1)");

    Console.Write("Användarnamn: ");
    string username = Console.ReadLine() ?? "";
    Console.Write("E-post: ");
    string email = Console.ReadLine() ?? "";
    Console.Write("Stad: ");
    string city = Console.ReadLine() ?? "";
    Console.Write("Om mig: ");
    string bio = Console.ReadLine() ?? "";

    var newUser = new User
    {
        Username = username,
        Email = email,
        Profile = new UserProfile { City = city, Bio = bio }
    };

    context.Users.Add(newUser);
    context.SaveChanges();
    PrintSuccess("\n✔ Användare och profil har skapats!");
    Pause();
}

// CREATE (1:N): Skapar ett nytt inlägg kopplat till en befintlig användare
static void CreatePost(AppDbContext context)
{
    Console.Clear();
    PrintHeader("SKAPA NYTT INLÄGG (1:N)");

    ShowShortUserList(context);
    Console.Write("\nAnge användarens ID: ");
    if (!int.TryParse(Console.ReadLine(), out int userId))
    {
        PrintError("Ogiltigt ID.");
        Pause();
        return;
    }

    var user = context.Users.Find(userId);
    if (user == null)
    {
        PrintError("Användaren hittades inte.");
        Pause();
        return;
    }

    Console.Write("Titel på inlägg: ");
    string title = Console.ReadLine() ?? "";
    Console.Write("Innehåll: ");
    string content = Console.ReadLine() ?? "";

    var post = new Post { Title = title, Content = content, UserId = userId };
    context.Posts.Add(post);
    context.SaveChanges();
    PrintSuccess("\n✔ Inlägget har publicerats!");
    Pause();
}

// CREATE (N:M): Kopplar en användare till en grupp
static void AddUserToGroup(AppDbContext context)
{
    Console.Clear();
    PrintHeader("LÄGG TILL ANVÄNDARE I GRUPP (N:M)");

    ShowShortUserList(context);
    Console.Write("\nAnge användarens ID: ");
    if (!int.TryParse(Console.ReadLine(), out int userId))
    {
        PrintError("Ogiltigt ID.");
        Pause();
        return;
    }

    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("\nTillgängliga grupper:");
    Console.ResetColor();
    foreach (var g in context.Groups)
    {
        Console.WriteLine($"  [{g.Id}] {g.Name} — {g.Description}");
    }

    Console.Write("\nAnge gruppens ID: ");
    if (!int.TryParse(Console.ReadLine(), out int groupId))
    {
        PrintError("Ogiltigt ID.");
        Pause();
        return;
    }

    var user = context.Users.Include(u => u.Groups).FirstOrDefault(u => u.Id == userId);
    var group = context.Groups.Find(groupId);

    if (user == null || group == null)
    {
        PrintError("Användare eller grupp hittades inte.");
        Pause();
        return;
    }

    if (!user.Groups.Contains(group))
    {
        user.Groups.Add(group);
        context.SaveChanges();
        PrintSuccess($"\n✔ {user.Username} har gått med i gruppen {group.Name}!");
    }
    else
    {
        PrintError("\nAnvändaren är redan med i denna grupp.");
    }
    Pause();
}

// CREATE (Like): Låter en användare gilla ett inlägg
static void LikePost(AppDbContext context)
{
    Console.Clear();
    PrintHeader("GILLA ETT INLÄGG (LIKE)");

    ShowShortUserList(context);
    Console.Write("\nAnge ID för användaren som gillar: ");
    if (!int.TryParse(Console.ReadLine(), out int userId))
    {
        PrintError("Ogiltigt ID.");
        Pause();
        return;
    }

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\nTillgängliga inlägg:");
    Console.ResetColor();
    foreach (var p in context.Posts.Include(p => p.User))
    {
        Console.WriteLine($"  [{p.Id}] \"{p.Title}\" av {p.User.Username}");
    }

    Console.Write("\nAnge inläggets ID: ");
    if (!int.TryParse(Console.ReadLine(), out int postId))
    {
        PrintError("Ogiltigt ID.");
        Pause();
        return;
    }

    bool alreadyLiked = context.Likes.Any(l => l.UserId == userId && l.PostId == postId);
    if (alreadyLiked)
    {
        PrintError("\nAnvändaren har redan gillat detta inlägg.");
        Pause();
        return;
    }

    context.Likes.Add(new Like { UserId = userId, PostId = postId });
    context.SaveChanges();
    PrintSuccess("\n♥ Gillamarkering sparad!");
    Pause();
}

// CREATE (Subscription): Låter en användare följa en annan användare
static void FollowUser(AppDbContext context)
{
    Console.Clear();
    PrintHeader("PRENUMERERA PÅ ANVÄNDARE (FOLLOW)");

    ShowShortUserList(context);
    Console.Write("\nAnge ditt användar-ID (följare): ");
    if (!int.TryParse(Console.ReadLine(), out int followerId))
    {
        PrintError("Ogiltigt ID.");
        Pause();
        return;
    }

    Console.Write("Ange ID på användaren du vill följa: ");
    if (!int.TryParse(Console.ReadLine(), out int followedId) || followerId == followedId)
    {
        PrintError("Ogiltigt ID (du kan inte följa dig själv).");
        Pause();
        return;
    }

    bool alreadyFollowing = context.Subscriptions
        .Any(s => s.FollowerId == followerId && s.FollowedUserId == followedId);

    if (alreadyFollowing)
    {
        PrintError("\nPrenumerationen finns redan.");
        Pause();
        return;
    }

    context.Subscriptions.Add(new Subscription
    {
        FollowerId = followerId,
        FollowedUserId = followedId
    });
    context.SaveChanges();
    PrintSuccess("\n✔ Prenumeration skapad!");
    Pause();
}

static void UpdateUserCity(AppDbContext context)
{
    Console.Clear();
    PrintHeader("UPPDATERA STAD I PROFIL (UPDATE)");

    ShowShortUserList(context);
    Console.Write("\nAnge användarens ID för att uppdatera stad: ");
    if (!int.TryParse(Console.ReadLine(), out int userId))
    {
        PrintError("Ogiltigt ID.");
        Pause();
        return;
    }

    var profile = context.UserProfiles.FirstOrDefault(p => p.UserId == userId);
    if (profile == null)
    {
        PrintError("Profilen hittades inte.");
        Pause();
        return;
    }

    Console.Write($"Nuvarande stad är {profile.City}. Ange ny stad: ");
    profile.City = Console.ReadLine() ?? profile.City;
    context.SaveChanges();
    PrintSuccess("\n✔ Staden har uppdaterats!");
    Pause();
}

static void DeleteUser(AppDbContext context)
{
    Console.Clear();
    PrintHeader("TA BORT ANVÄNDARE (DELETE)");

    ShowShortUserList(context);
    Console.Write("\nAnge användarens ID att ta bort: ");
    if (!int.TryParse(Console.ReadLine(), out int userId))
    {
        PrintError("Ogiltigt ID.");
        Pause();
        return;
    }

    var user = context.Users.Find(userId);
    if (user == null)
    {
        PrintError("Användaren hittades inte.");
        Pause();
        return;
    }

    var userLikes = context.Likes.Where(l => l.UserId == userId);
    var userSubs = context.Subscriptions.Where(s => s.FollowerId == userId || s.FollowedUserId == userId);
    context.Likes.RemoveRange(userLikes);
    context.Subscriptions.RemoveRange(userSubs);

    context.Users.Remove(user);
    context.SaveChanges();
    PrintSuccess($"\n✔ Användaren {user.Username} har tagits bort.");
    Pause();
}

static void PrintHeader(string title)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
    Console.WriteLine($"║  {title.PadRight(58)}  ║");
    Console.WriteLine("╚══════════════════════════════════════════════════════════════╝\n");
    Console.ResetColor();
}

static void PrintMenuOption(string number, string text, string tag)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write($"  [{number}] ");
    Console.ForegroundColor = ConsoleColor.White;
    Console.Write($"{text} ");
    Console.ForegroundColor = ConsoleColor.DarkCyan;
    Console.WriteLine(tag);
    Console.ResetColor();
}

static void ShowShortUserList(AppDbContext context)
{
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("Befintliga användare:");
    foreach (var u in context.Users)
    {
        Console.WriteLine($"  ID: {u.Id} — {u.Username}");
    }
    Console.ResetColor();
}

static void PrintSuccess(string message)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(message);
    Console.ResetColor();
}

static void PrintError(string message)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(message);
    Console.ResetColor();
}

static void Pause()
{
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("\nTryck på valfri tangent för att återgå till menyn...");
    Console.ResetColor();
    Console.ReadKey();
}
