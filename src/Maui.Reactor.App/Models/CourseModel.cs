namespace Maui.Reactor.App.Models;

internal record CourseModel
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public string Title { get; private init; }
    public string SubTitle { get; private init; }
    public string Caption { get; private init; }
    public Color Color { get; private init; }
    public string Image { get; private init; }

    public static CourseModel[] Courses { get; } =
    [
        new()
        {
            Title = "Animations in SwiftUI",
            SubTitle = "Build and animate an iOS app from scratch",
            Caption = "20 sections - 3 hours",
            Color = Color.FromUint(0xFF7850F0),
            Image = "topic_1.png"
        },
        new()
        {
            Title = "Build Quick Apps with SwiftUI",
            SubTitle =
                "Apply your Swift and SwiftUI knowledge by building real, quick and various applications from scratch",
            Caption = "47 sections - 11 hours",
            Color = Color.FromUint(0xFF6792FF),
            Image = "topic_2.png"
        },
        new()
        {
            Title = "Build a SwiftUI app for iOS 15",
            SubTitle =
                "Design and code a SwiftUI 3 app with custom layouts, animations and gestures using Xcode 13, SF Symbols 3, Canvas, Concurrency, Searchable and a whole lot more",
            Caption = "21 sections - 4 hours",
            Color = Color.FromUint(0xFF005FE7),
            Image = "topic_1.png"
        }
    ];

    public static CourseModel[] CourseSections { get; } =
    [
        new()
        {
            Title = "State Machine",
            SubTitle = "Watch video - 15 mins",
            Caption = "21 sections - 4 hours",
            Color = Color.FromUint(0xFF9CC5FF),
            Image = "topic_2.png"
        },
        new()
        {
            Title = "Animated Menu",
            SubTitle = "Watch video - 10 mins",
            Caption = "21 sections - 4 hours",
            Color = Color.FromUint(0xFF6E6AE8),
            Image = "topic_1.png"
        },
        new()
        {
            Title = "Tab Bar",
            SubTitle = "Watch video - 8 mins",
            Caption = "21 sections - 4 hours",
            Color = Color.FromUint(0xFF005FE7),
            Image = "topic_2.png"
        },
        new()
        {
            Title = "Button",
            SubTitle = "Watch video - 9 mins",
            Caption = "21 sections - 4 hours",
            Color = Color.FromUint(0xFFBBA6FF),
            Image = "topic_1.png"
        }
    ];
}
