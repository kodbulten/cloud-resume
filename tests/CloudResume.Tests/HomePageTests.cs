using Bunit;
using CloudResume.Client.Models;
using CloudResume.Client.Pages;

namespace CloudResume.Tests;

public class HomePageTests : BunitContext
{
    private static readonly Resume Resume = Resume.Current;

    [Fact]
    public void RendersFullName_AsThePageHeading()
    {
        var cut = Render<Home>();

        Assert.Equal(Resume.FullName, cut.Find("h1").TextContent.Trim());
    }

    [Fact]
    public void RendersTitleAndLocation()
    {
        var cut = Render<Home>();
        var markup = cut.Markup;

        Assert.Contains(Resume.Title, markup);
        Assert.Contains(Resume.Location, markup);
    }

    [Fact]
    public void RendersAMailtoLink_ForTheEmail()
    {
        var cut = Render<Home>();

        var mailto = cut.Find($"a[href='mailto:{Resume.Email}']");
        Assert.Equal(Resume.Email, mailto.TextContent.Trim());
    }

    [Fact]
    public void RendersEverySkill()
    {
        var cut = Render<Home>();

        var rendered = cut.FindAll(".resume__skills li").Select(li => li.TextContent.Trim()).ToList();
        Assert.Equal(Resume.Skills, rendered);
    }

    [Fact]
    public void RendersOneItemPerExperienceEntry_WithRoleAndCompany()
    {
        var cut = Render<Home>();

        var headings = cut.FindAll(".resume__item h3").Select(h => h.TextContent).ToList();
        Assert.Equal(Resume.Experience.Count, headings.Count);
        Assert.All(Resume.Experience, job =>
            Assert.Contains(headings, h => h.Contains(job.Role) && h.Contains(job.Company)));
    }

    [Fact]
    public void RendersEveryExperienceHighlight()
    {
        var cut = Render<Home>();
        var markup = cut.Markup;

        Assert.All(
            Resume.Experience.SelectMany(e => e.Highlights),
            highlight => Assert.Contains(highlight, markup));
    }

    [Fact]
    public void RendersSectionHeadingsForEachResumeSection()
    {
        var cut = Render<Home>();

        var sectionHeadings = cut.FindAll("section h2").Select(h => h.TextContent.Trim()).ToList();
        Assert.Contains("Summary", sectionHeadings);
        Assert.Contains("Experience", sectionHeadings);
        Assert.Contains("Skills", sectionHeadings);
        Assert.Contains("Education", sectionHeadings);
    }
}
