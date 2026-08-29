namespace CloudResume.Client.Models;

/// <summary>
/// Strongly-typed resume content. Edit <see cref="Current"/> to update the site —
/// the component layer just renders whatever is here, and the tests assert against it.
/// </summary>
public sealed record Resume
{
    public required string FullName { get; init; }
    public required string Title { get; init; }
    public required string Location { get; init; }
    public required string Email { get; init; }
    public required string Summary { get; init; }
    public required IReadOnlyList<string> Links { get; init; }
    public required IReadOnlyList<ExperienceItem> Experience { get; init; }
    public required IReadOnlyList<string> Skills { get; init; }
    public required IReadOnlyList<EducationItem> Education { get; init; }

    /// <summary>The content rendered by the site. Replace the placeholders below.</summary>
    public static Resume Current { get; } = new()
    {
        FullName = "Your Name",
        Title = "Cloud / Platform Engineer",
        Location = "Stockholm, Sweden",
        Email = "you@example.com",
        Summary =
            "Engineer focused on cloud infrastructure and developer platforms. "
            + "This page is a Blazor WebAssembly app deployed to Azure Static Web Apps "
            + "through a GitHub Actions pipeline that runs the test suite before every deploy.",
        Links = new[]
        {
            "https://github.com/your-handle",
            "https://www.linkedin.com/in/your-handle",
        },
        Experience = new[]
        {
            new ExperienceItem
            {
                Role = "Senior Cloud Engineer",
                Company = "Example AB",
                Start = new DateOnly(2022, 3, 1),
                End = null,
                Highlights = new[]
                {
                    "Owned the Azure landing zone and IaC (Bicep) for 20+ product teams.",
                    "Cut mean deployment time from 40 min to 6 min with a redesigned CI/CD flow.",
                },
            },
            new ExperienceItem
            {
                Role = "DevOps Engineer",
                Company = "Sample Corp",
                Start = new DateOnly(2019, 8, 1),
                End = new DateOnly(2022, 2, 1),
                Highlights = new[]
                {
                    "Migrated 60 services from VMs to containers on AKS.",
                    "Introduced infrastructure testing and policy-as-code with OPA.",
                },
            },
        },
        Skills = new[]
        {
            "Azure", "C#", ".NET", "Blazor", "Bicep / Terraform",
            "GitHub Actions", "Kubernetes", "Observability",
        },
        Education = new[]
        {
            new EducationItem
            {
                Qualification = "M.Sc. Computer Science",
                Institution = "KTH Royal Institute of Technology",
                Year = 2019,
            },
        },
    };
}

public sealed record ExperienceItem
{
    public required string Role { get; init; }
    public required string Company { get; init; }
    public required DateOnly Start { get; init; }
    public DateOnly? End { get; init; }
    public required IReadOnlyList<string> Highlights { get; init; }

    public string Period =>
        $"{Start:MMM yyyy} – {(End is { } e ? e.ToString("MMM yyyy") : "Present")}";
}

public sealed record EducationItem
{
    public required string Qualification { get; init; }
    public required string Institution { get; init; }
    public required int Year { get; init; }
}
