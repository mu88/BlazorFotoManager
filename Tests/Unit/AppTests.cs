using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using BunitContext = Bunit.BunitContext;

namespace Tests.Unit;

[TestFixture]
[Category("Unit")]
public sealed class AppTests
{
    [Test]
    public void Render_WithUnknownRoute_ShowsNotFoundMessageInMainLayout()
    {
        // Arrange
        using var context = new BunitContext();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/missing-page");

        // Act
        var cut = context.Render<FotoManager.App>();

        // Assert
        cut.Find(".main .content > p").TextContent.Should().Be("Sorry, there's nothing at this address.");
    }
}
