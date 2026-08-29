using CloudResume.Client.Models;

namespace CloudResume.Tests;

public class ResumeDataTests
{
    private static readonly Resume Resume = Resume.Current;

    [Fact]
    public void RequiredTextFields_AreNotBlank()
    {
        Assert.False(string.IsNullOrWhiteSpace(Resume.FullName));
        Assert.False(string.IsNullOrWhiteSpace(Resume.Title));
        Assert.False(string.IsNullOrWhiteSpace(Resume.Location));
        Assert.False(string.IsNullOrWhiteSpace(Resume.Summary));
    }

    [Fact]
    public void Email_LooksLikeAnEmailAddress()
    {
        Assert.Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", Resume.Email);
    }

    [Fact]
    public void CoreSections_AreNonEmpty()
    {
        Assert.NotEmpty(Resume.Links);
        Assert.NotEmpty(Resume.Experience);
        Assert.NotEmpty(Resume.Skills);
        Assert.NotEmpty(Resume.Education);
    }

    [Fact]
    public void EveryExperienceItem_HasCompanyRoleAndAtLeastOneHighlight()
    {
        Assert.All(Resume.Experience, job =>
        {
            Assert.False(string.IsNullOrWhiteSpace(job.Role));
            Assert.False(string.IsNullOrWhiteSpace(job.Company));
            Assert.NotEmpty(job.Highlights);
        });
    }

    [Fact]
    public void Experience_IsOrderedMostRecentFirst()
    {
        var starts = Resume.Experience.Select(e => e.Start).ToList();
        var sorted = starts.OrderByDescending(d => d).ToList();
        Assert.Equal(sorted, starts);
    }

    [Fact]
    public void Experience_EndDate_IsNeverBeforeStartDate()
    {
        Assert.All(Resume.Experience, job =>
        {
            if (job.End is { } end)
            {
                Assert.True(end >= job.Start, $"{job.Company}: end {end} precedes start {job.Start}");
            }
        });
    }

    [Fact]
    public void Period_RendersPresent_ForAnOngoingRole()
    {
        var ongoing = new ExperienceItem
        {
            Role = "x",
            Company = "y",
            Start = new DateOnly(2020, 1, 1),
            End = null,
            Highlights = new[] { "z" },
        };

        Assert.EndsWith("Present", ongoing.Period);
    }

    [Fact]
    public void Links_AreAbsoluteHttpUrls()
    {
        Assert.All(Resume.Links, link =>
        {
            Assert.True(
                Uri.TryCreate(link, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps),
                $"'{link}' is not an absolute http(s) URL");
        });
    }
}
